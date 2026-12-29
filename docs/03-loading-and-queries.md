## 3. Загрузка данных и запросы

### 3.1. Как LINQ → SQL
* При вызове LINQ‑метода (`Where`, `Select`, `Include`) EF Core строит *Expression Tree*.
* Конвертер анализирует дерево и генерирует ANSI‑SQL. Для `Include` создаются `LEFT JOIN`‑ы, для `Where` – `WHERE`‑условия, для `GroupBy` – `GROUP BY` и т.д.
* Под капотом используется **Query Provider** (`IQueryProvider`). Он может «перекрывать» часть логики (например, `AsSplitQuery` меняет стратегию JOIN‑ов).

### 3.2. Логирование SQL‑запросов
В `appsettings.Development.json` можно включить логирование команд:
```json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```
После запуска приложение пишет в консоль все SQL‑операции. Это удобно для отладки и оценки производительности.

### 3.3. Стратегии загрузки
| Стратегия | Как использовать | Пример | Когда применяем |
|-----------|------------------|--------|-----------------|
| **Eager** | `Include`, `ThenInclude` | `context.Students.Include(s => s.Course).Include(s => s.Subjects)` | Когда нужно сразу получить все связанные сущности.
| **Explicit** | `context.Entry(entity).Collection(e => e.Subjects).LoadAsync()` | `await context.Entry(student).Collection(s => s.Subjects).LoadAsync();` | Когда только часть связей нужна, а остальные нет.
| **Lazy** | Публичные `virtual` свойства + `UseLazyLoadingProxies()` | `var name = student.Course.Name;` | Для «на лету» загрузки, но с осторожностью – может привести к N+1.

#### 3.3.1. Пример Eager
```csharp
var students = await db.Students
    .Include(s => s.Profile)
    .Include(s => s.Course)
    .Include(s => s.Subjects)
    .ToListAsync();
```
EF Core генерирует один запрос с несколькими `LEFT JOIN`.

#### 3.3.2. Пример Explicit
```csharp
var student = await db.Students.FindAsync(id);
await db.Entry(student).Collection(s => s.Subjects).LoadAsync();
```
Сделает отдельный запрос для `Subjects`.

#### 3.3.3. Пример Lazy
В проекте `LazyLoadingProxies` не включён, но можно подключить так:
```csharp
services.AddDbContext<AcademyContext>(options =>
    options.UseLazyLoadingProxies().UseSqlite("Data Source=academy.db"));
```
Тогда навигационные свойства будут загружаться «на лету».

### 3.4. Пример из проекта
В `Program.cs` при инициализации базы данные загружаются с помощью `Include`/`ThenInclude`:
```csharp
student1.Subjects.Add(subject1);
```
В контроллере `StudentsController` можно увидеть следующий код:
```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
{
    var students = await _context.Students
        .Include(s => s.Course)
        .Include(s => s.Subjects)
        .ToListAsync();
    // преобразование в DTO
    return students.Select(ToDto).ToList();
}
```

### 3.5. Проблема N+1
Если вы запросите `students = await _context.Students.ToListAsync()` и потом в цикле обращаетесь к `student.Course.Name`, EF выполнит отдельный запрос к `Courses` для каждого студента – это N+1.
* **Решение** – использовать `Include` или `AsSplitQuery`/`AsSingleQuery`:
```csharp
var students = await _context.Students
    .AsSplitQuery()
    .Include(s => s.Course)
    .ToListAsync();
```
* В случае Many‑to‑Many это может быть тяжёлым, поэтому иногда лучше использовать `Explicit Loading` только нужных связей.

### 3.6. Типичные ошибки новичков
1. **Не используете `AsNoTracking` в read‑only** – лишний расход памяти и CPU.
2. **Забыли `Include`** – получаете `NullReferenceException` при сериализации, если навигация не загружена.
3. **Проблема циклической сериализации** – `Student` содержит `Course`, который содержит список `Students` и т.д. В результате `System.Text.Json` выбрасывает `JsonException`. Решения – DTO, `[JsonIgnore]` или `ReferenceHandler.Preserve`.
4. **Слишком большие `Include`** – одна сложная `Include` может превратиться в огромный JOIN‑запрос, ухудшающий производительность. Лучше разбивать запросы.

### 3.7. Полезные ссылки
* [Загрузка связанных данных](https://learn.microsoft.com/ru-ru/ef/core/querying/related-data)
* [Tracking vs NoTracking](https://learn.microsoft.com/ru-ru/ef/core/querying/tracking)