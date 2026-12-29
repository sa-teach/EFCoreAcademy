## 2. Связи и Fluent API

### 2.1. Что это и зачем
* В реляционных БД объекты связаны через внешние ключи. В EF Core эти связи описываются через **навигационные свойства** и **Fluent API**.
* `IEntityTypeConfiguration<T>` – интерфейс, позволяющий вынести конфигурацию в отдельный класс и избежать «прямой» маппинга в `OnModelCreating`.
* В проекте все конфигурации находятся в папке `Data/Configurations` и применяются автоматически через `modelBuilder.ApplyConfigurationsFromAssembly`.

### 2.2. Типы связей
| Тип | Пример | Как выглядит в БД |
|-----|--------|--------------------|
| One‑to‑One | `Student` ↔ `StudentProfile` | FK в таблице `StudentProfile` (`StudentId`) с ограничением UNIQUE.
| One‑to‑Many | `Course` → `Student` | FK в `Students` (`CourseId`).
| Many‑to‑Many | `Student` ↔ `Subject` | Таблица‑связь `StudentSubject` с двумя FK.

### 2.3. Навигационные свойства в модели
```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public int? CourseId { get; set; }
    public Course Course { get; set; } // навигация к родителю
    public StudentProfile Profile { get; set; } // навигация к профилю
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>(); // Many‑to‑Many
}
```
* `ICollection<Subject>` и `Subject.Students` реализуют M:N.

### 2.4. Fluent API в `StudentConfiguration`
```csharp
public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        // 1:1 с профилем
        builder.HasOne(s => s.Profile)
            .WithOne(p => p.Student)
            .HasForeignKey<StudentProfile>(p => p.StudentId)
            .OnDelete(DeleteBehavior.Cascade); // при удалении студента удаляется профиль

        // 1:N с курсом
        builder.HasOne(s => s.Course)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Restrict); // нельзя удалить курс пока есть студенты

        // M:N со студентами и предметами
        builder.HasMany(s => s.Subjects)
            .WithMany(sub => sub.Students)
            .UsingEntity(j => j.ToTable("StudentSubject")); // таблица‑связь без собственного entity
    }
}
```
* `UsingEntity` – создаёт таблицу `StudentSubject` с двумя FK (`StudentId`, `SubjectId`).
* `DeleteBehavior` управляет поведением при удалении: `Cascade`, `Restrict`, `SetNull`, `NoAction`.

### 2.5. Пример сгенерированного DDL
* **StudentProfile**
```sql
CREATE TABLE "StudentProfiles" (
    "Id" INTEGER PRIMARY KEY AUTOINCREMENT,
    "Bio" TEXT,
    "DateOfBirth" TEXT,
    "StudentId" INTEGER NOT NULL,
    CONSTRAINT "FK_StudentProfiles_Students_StudentId"
        FOREIGN KEY("StudentId") REFERENCES "Students"("Id")
        ON DELETE CASCADE
);
```
* **StudentSubject**
```sql
CREATE TABLE "StudentSubject" (
    "StudentId" INTEGER NOT NULL,
    "SubjectId" INTEGER NOT NULL,
    PRIMARY KEY("StudentId", "SubjectId"),
    CONSTRAINT "FK_StudentSubject_Students_StudentId"
        FOREIGN KEY("StudentId") REFERENCES "Students"("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_StudentSubject_Subjects_SubjectId"
        FOREIGN KEY("SubjectId") REFERENCES "Subjects"("Id") ON DELETE CASCADE
);
```

### 2.6. Типичные ошибки новичков
1. **Не указан FK** – если пропустить `.HasForeignKey`, EF создаст FK по конвенции, но может упасть при миграции из‑за дублирования ключей.
2. **Неправильный DeleteBehavior** – часто ставят `Cascade` там, где нужно `Restrict`, что приводит к неожиданным удалённым данным.
3. **Кросс‑сущностные циклы** – при сериализации DTO с включёнными навигациями может возникнуть `JsonException` из‑за циклической ссылки. Решение – использовать `DTO`‑классы или атрибут `[JsonIgnore]`.
4. **Проблема с Many‑to‑Many без промежуточного класса** – при необходимости хранить дополнительную информацию (например, оценку) придётся создать явный `StudentSubject`‑entity, иначе EF не сможет хранить атрибуты.

### 2.7. Полезные ссылки
* [Моделирование связей](https://learn.microsoft.com/ru-ru/ef/core/modeling/relationships)