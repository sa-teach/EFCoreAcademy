## 1. Что такое ORM и EF Core

### 1.1. Зачем нужна ORM
* В традиционном «чистом» подходе разработчик пишет SQL‑запросы вручную, парсит результаты в объекты и сохраняет их обратно в БД. Это громоздко, подвержено ошибкам и приводит к «техническому долгу».
* **ORM** (Object‑Relational Mapping) решает задачу «привязки» классов к таблицам и автоматически генерирует SQL‑операции, основанные на изменениях объектов. Это снижает количество строк кода, повышает читаемость и делает миграцию схемы простейшей.
* EF Core – современная кроссплатформенная реализация ORM от Microsoft. Работает на .NET 6‑12, поддерживает SQLite, PostgreSQL, SQL Server, MySQL и др.

### 1.2. Как это работает «под капотом»
1. **Моделирование** – Вы создаёте POCO‑классы (`Student`, `Course` и т.д.). EF Core использует их свойства, чтобы построить *модель данных*.
2. **Маппинг** – с помощью Fluent API или соглашений EF определяет таблицы, столбцы, PK, FK, индексы. Это описывается в `OnModelCreating`.
3. **Сгенерированный SQL** – когда вы пишете LINQ‑запрос, EF Core анализирует Expression Tree и конвертирует его в ANSI‑SQL, учитывая провайдер.
4. **Отслеживание изменений** – `DbContext` хранит копию исходного состояния сущностей. При `SaveChangesAsync` сравнивает их и формирует `INSERT/UPDATE/DELETE`.
5. **Миграции** – EF Core генерирует C#‑классы миграций, которые представляют изменение схемы. Команда `dotnet ef database update` применяет их к БД.

## 2. DbContext и DbSet<T>

### 2.1. DbContext
```csharp
public class AcademyContext : DbContext
{
    public AcademyContext(DbContextOptions<AcademyContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Subject> Subjects => Set<Subject>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Автоматически применяем конфигурации из assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AcademyContext).Assembly);
    }
}
```
* `DbContext` – основной класс для работы с БД. Он хранит `DbContextOptions` (строку подключения, провайдер и т.д.) и обеспечивает `ChangeTracker`.
* В DI‑контейнере ASP.NET Core обычно регистрируется как `AddDbContext<AcademyContext>(options => …)`.

### 2.2. DbSet<T>
* `DbSet<T>` – это «таблица» в контексте. Через него вы делаете LINQ‑запросы.
* В примере выше `Students` – это набор всех записей в таблице `Students`.
* Для простоты можно объявлять свойства `public DbSet<T> …` или использовать лямбда‑синтаксис `=> Set<T>()`.

## 3. Жизненный цикл контекста

1. **Создание** – ASP.NET Core создает экземпляр `AcademyContext` для каждого HTTP‑запроса (scoped lifetime).
2. **Выполнение запросов** – вы используете `await _context.Students.ToListAsync();`.
3. **Сохранение** – `await _context.SaveChangesAsync();` генерирует необходимые SQL‑операции.
4. **Уничтожение** – после завершения запроса контекст автоматически удаляется.

## 4. Change Tracking и AsNoTracking

### 4.1. Change Tracking
* При первом чтении сущности EF Core сохраняет её исходное состояние.
* Когда вы меняете свойства, контекст помечает сущность как «модифицированную».
* При `SaveChangesAsync` происходит сравнение и генерируется `UPDATE`‑запрос.

### 4.2. AsNoTracking
* `AsNoTracking()` отключает механизм отслеживания.
* Это полезно для read‑only сценариев, повышая производительность и экономя память.
* Пример:
```csharp
var students = await _context.Students.AsNoTracking().ToListAsync();
```
* **Ключевой момент** – объекты, загруженные через `AsNoTracking`, **не** участвуют в `SaveChangesAsync`. Любые изменения останутся незаписанными.

## 5. Практический пример из проекта

### 5.1. Регистрация контекста в Program.cs
```csharp
builder.Services.AddDbContext<AcademyContext>(options =>
{
    var provider = builder.Configuration.GetValue<string>("DatabaseProvider");
    switch (provider)
    {
        case "Sqlite":
            options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
            break;
        case "Postgres":
            options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
            break;
        case "SqlServer":
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
            break;
        default:
            options.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
            break;
    }
});
```
### 5.2. Применение миграций и seed‑данных
```csharp
private static async Task EnsureDatabaseSeededAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AcademyContext>();
    await db.Database.MigrateAsync(); // Применяем все миграции

    if (await db.Students.AnyAsync()) return; // Уже есть данные
    // ... создание тестовых записей
    await db.SaveChangesAsync();
}
```
* Миграция `InitialCreate` генерирует `CREATE TABLE`‑запросы для `Students`, `Courses`, `Subjects`, `StudentProfile`, `StudentSubject`.
* В примере ниже показано, как создаётся студент с профильными данными.
```csharp
var student = new Student
{
    Name = "Иван Петров",
    Email = "ivan@academy.local",
    CourseId = course1.Id,
    Profile = new StudentProfile
    {
        Bio = "Увлекаюсь backend.",
        DateOfBirth = new DateOnly(2000, 5, 15)
    }
};
db.Students.Add(student);
await db.SaveChangesAsync();
```

## 6. Сгенерированный SQL
### 6.1. Создание таблиц
* **Student**
```sql
CREATE TABLE "Students" (
    "Id" INTEGER PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "CourseId" INTEGER,
    CONSTRAINT "FK_Students_Courses_CourseId" FOREIGN KEY("CourseId") REFERENCES "Courses"("Id") ON DELETE RESTRICT
);
```
* **StudentProfile**
```sql
CREATE TABLE "StudentProfiles" (
    "Id" INTEGER PRIMARY KEY AUTOINCREMENT,
    "Bio" TEXT,
    "DateOfBirth" TEXT,
    "StudentId" INTEGER NOT NULL,
    CONSTRAINT "FK_StudentProfiles_Students_StudentId" FOREIGN KEY("StudentId") REFERENCES "Students"("Id") ON DELETE CASCADE
);
```
### 6.2. SELECT с Include
```csharp
var students = await db.Students
    .Include(s => s.Profile)
    .Include(s => s.Course)
    .Include(s => s.Subjects)
    .ToListAsync();
```
EF Core генерирует один запрос с несколькими `LEFT JOIN`:
```sql
SELECT "s".*,
       "p".*,
       "c".*,
       "sub".*
FROM "Students" AS "s"
LEFT JOIN "StudentProfiles" AS "p" ON "s"."Id" = "p"."StudentId"
LEFT JOIN "Courses" AS "c" ON "s"."CourseId" = "c"."Id"
LEFT JOIN "StudentSubject" AS "ss" ON "s"."Id" = "ss"."StudentId"
LEFT JOIN "Subjects" AS "sub" ON "ss"."SubjectId" = "sub"."Id";
```

## 7. Типичные ошибки новичков
1. **Потеря отслеживания** – забываете убрать `AsNoTracking`, а затем пытаетесь изменить сущность, но `SaveChangesAsync` ничего не сохраняет.
2. **Неверный внешний ключ** – не указали `HasForeignKey` в конфигурации, EF Core создаёт FK по конвенции, но он может ссылаться на неправильное поле.
3. **Проблема N+1** – не используете `Include` для связанных сущностей, поэтому при сериализации происходит N+1 запросов к БД.
4. **Проблема циклической сериализации** – при `Include` навигационных свойств, которые указывают друг на друга, `System.Text.Json` выбрасывает исключение. Решение – отключить сериализацию навигационных свойств, использовать DTO, либо пометить `[JsonIgnore]`.

## 8. Полезные ссылки
* [EF Core – официальная документация](https://learn.microsoft.com/ru-ru/ef/core/)
* [Change Tracking](https://learn.microsoft.com/ru-ru/ef/core/change-tracking)
* [AsNoTracking](https://learn.microsoft.com/ru-ru/ef/core/querying/tracking)
* [Миграции](https://learn.microsoft.com/ru-ru/ef/core/managing-schemas/migrations)