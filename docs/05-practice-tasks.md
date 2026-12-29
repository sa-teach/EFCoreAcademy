## 5. Практические задания

Ниже перечислены все 6 практических заданий из `README.md` с чек‑листом для проверки выполнения.

### Задание 1 – Teacher и связь с Course
* Добавьте сущность `Teacher`.
* Связь **Teacher → Course** (один преподаватель ведёт много курсов).
* Добавьте `DbSet<Teacher>` в `AcademyContext`.
* Настройте связь в `OnModelCreating` через `IEntityTypeConfiguration<Teacher>`.
* Создайте миграцию и примените.
* **Чек‑лист:**
  - Сущность имеет `Id`, `Name` и `ICollection<Course>`.
  - `Course.TeacherId` – внешний ключ.
  - В `TeacherConfiguration` `builder.HasMany(t => t.Courses).WithOne(c => c.Teacher).HasForeignKey(c => c.TeacherId).OnDelete(DeleteBehavior.Cascade);`
  - В контроллере `TeachersController` реализованы CRUD‑методы.

### Задание 2 – Явная таблица StudentSubject с полем Mark
* Создайте класс `StudentSubject` с полями `StudentId`, `SubjectId`, `Mark`.
* Настройте связи через `UsingEntity` с ключами.
* Обновите контроллеры, чтобы можно было задать оценку.
* **Чек‑лист:**
  - Таблица‑связь `StudentSubject` имеет composite primary key.
  - `Mark` хранится как `int`.
  - В запросе `StudentSubjects` можно получить `Mark`.

### Задание 3 – Индексы через Fluent API
* Добавьте уникальный индекс по `Student.Email`.
* Добавьте индекс по `Course.Name`.
* Создайте миграцию.
* **Чек‑лист:**
  - В `StudentConfiguration` `builder.HasIndex(s => s.Email).IsUnique();`
  - В `CourseConfiguration` `builder.HasIndex(c => c.Name);`

### Задание 4 – DeleteBehavior
* Для связей **Student–Profile**, **Course–Student**, **Student–Subject** явно укажите поведение.
* Объясните выбранный вариант в комментариях.
* **Чек‑лист:**
  - `StudentProfile` удаляется при удалении `Student` (Cascade).
  - `Course` нельзя удалять пока есть `Student` (Restrict).
  - `StudentSubject` – при удалении `Student`/`Subject` строки в связке удаляются (Cascade).

### Задание 5 – AsNoTracking()
* В одном из GET‑методов уберите `AsNoTracking()` и продемонстрируйте, что объект отслеживается.
* Верните `AsNoTracking()` для read‑only сценариев.
* **Чек‑лист:**
  - В контроллере `GetStudent(id)` без `AsNoTracking` вы видите `ChangeTracker` в дебаге.
  - После изменения свойства и вызова `SaveChangesAsync()` происходит `UPDATE`.

### Задание 6 – Логирование SQL‑запросов
* В `appsettings.Development.json` включите `Microsoft.EntityFrameworkCore.Database.Command` на уровень `Information`.
* Запустите приложение и посмотрите SQL‑запросы в консоли.
* **Чек‑лист:**
  - Файл настроек содержит нужную секцию.
  - В консоли виден SQL для запроса `SELECT` из `Students`.

## Итоговое задание – Мини‑домен со всеми типами связей
* Создайте новый проект или папку `MiniDomain`.
* Реализуйте три типа связей, используя Fluent API.
* Создайте миграцию и проверьте в SQLite.
* В одном из GET‑методов покажите `Include` для связанных данных.
* В конце напишите, какие таблицы создались и как они связаны.

### Проверка
1. Сформировать `SELECT` с `Include` и убедиться, что связанные данные загружаются.
2. Убедиться, что миграция генерирует таблицы, внешние ключи и таблицу связи для M:N.
 
## Подробное описание практических заданий
Каждое задание разбито на **цель**, **путь реализации** и **проверку**. При выполнении учитывайте, что проект использует **.NET 10**, **EF Core 10** и **Swagger** (OpenAPI) для тестирования.

### Задание 1 – Teacher и связь с Course
**Цель**: Добавить сущность `Teacher` и реализовать связь *один‑ко‑многим* с `Course`.
#### Подсказка
1. **Файлы**: `Models/Teacher.cs`, `Data/AcademyContext.cs`, `Configurations/TeacherConfiguration.cs` (если используется `IEntityTypeConfiguration`).
2. **Fluent API**: `builder.HasMany(t => t.Courses).WithOne(c => c.Teacher).HasForeignKey(c => c.TeacherId).OnDelete(DeleteBehavior.Cascade);`
3. **Migrations**: `dotnet ef migrations add TeacherAdd`.
#### Пример .http запросов
````http
POST https://localhost:5084/api/teachers
Content-Type: application/json

{
  "name": "Dr. Ivanov"
}
````

````http
GET https://localhost:5084/api/courses?teacherId=1
````
#### Чек‑лист
- [ ] Сущность `Teacher` имеет `Id`, `Name`, `ICollection<Course>`.
- [ ] `Course.TeacherId` – внешний ключ (int?).
- [ ] `DbSet<Teacher>` в `AcademyContext`.
- [ ] Конфигурация в `OnModelCreating` или отдельный конфиг.
- [ ] Миграция успешно генерируется и применима.
- [ ] Swagger показывает CRUD‑эндпоинты для `Teachers`.

---

### Задание 2 – Явная таблица StudentSubject с полем Mark
**Цель**: Переписать отношение *многие‑ко‑многим* `Student‑Subject`, добавив поле `Mark`.
#### Подсказка
1. **Файлы**: `Models/StudentSubject.cs`, `Data/AcademyContext.cs`, конфиг `StudentSubjectConfiguration` (если нужен). 
2. **Fluent API**: `modelBuilder.Entity<Student>()
    .HasMany(s => s.Subjects)
    .WithMany(su => su.Students)
    .UsingEntity<StudentSubject>(
        j => j.HasOne(ss => ss.Subject).WithMany().HasForeignKey(ss => ss.SubjectId),
        j => j.HasOne(ss => ss.Student).WithMany().HasForeignKey(ss => ss.StudentId),
        j => {
            j.HasKey(ss => new { ss.StudentId, ss.SubjectId });
            j.Property(ss => ss.Mark).IsRequired();
        });`
3. **Migrations**: `dotnet ef migrations add StudentSubjectWithMark`.
#### Пример .http запросов
````http
POST https://localhost:5084/api/studentsubjects
Content-Type: application/json

{
  "studentId": 1,
  "subjectId": 3,
  "mark": 85
}
````
#### Чек‑лист
- [ ] Класс `StudentSubject` имеет составной ключ и свойство `Mark` (int).
- [ ] Миграция добавляет таблицу с нужными FK.
- [ ] GET `/api/studentsubjects?studentId=1` возвращает оценки.
- [ ] В Swagger доступен эндпоинт `POST /api/studentsubjects`.

---

### Задание 3 – Индексы через Fluent API
**Цель**: Улучшить производительность и целостность данных с помощью индексов.
#### Подсказка
1. **Файлы**: `Configurations/StudentConfiguration.cs`, `Configurations/CourseConfiguration.cs`.
2. **Fluent API**:
```csharp
builder.HasIndex(s => s.Email).IsUnique(); // Student
builder.HasIndex(c => c.Name); // Course
```
3. **Migrations**: `dotnet ef migrations add Indexes`.
#### Пример .http запросов
````http
GET https://localhost:5084/api/students?email=test@example.com
````
#### Чек‑лист
- [ ] Идентификатор `Email` у `Student` уникален.
- [ ] Поиск по `Course.Name` быстрее (проверьте в профайлере EF).
- [ ] Миграция создала индексы.

---

### Задание 4 – DeleteBehavior
**Цель**: Настроить поведение при удалении связанных сущностей.
#### Подсказка
1. **Файлы**: `Configurations/StudentProfileConfiguration.cs`, `Configurations/CourseConfiguration.cs`, `Configurations/StudentSubjectConfiguration.cs`.
2. **DeleteBehavior**:
```csharp
builder.HasOne(sp => sp.Student)
    .WithMany(s => s.Subjects)
    .HasForeignKey(sp => sp.StudentId)
    .OnDelete(DeleteBehavior.Cascade);
builder.HasOne(c => c.Student)
    .WithMany(s => s.Courses)
    .HasForeignKey(c => c.StudentId)
    .OnDelete(DeleteBehavior.Restrict);
```
#### Пример .http запросов
````http
DELETE https://localhost:5084/api/students/1
````
При этом все связанные `StudentSubject` удаляются автоматически, а попытка удалить `Course` с учениками возвращает 409 Conflict.
#### Чек‑лист
- [ ] `StudentProfile` удаляется с `Cascade`.
- [ ] `Course` с `Restrict` (не удаляется, пока есть `Student`).
- [ ] `StudentSubject` с `Cascade` при удалении `Student`/`Subject`.

---

### Задание 5 – AsNoTracking()
**Цель**: Показать, как `AsNoTracking` влияет на отслеживание сущностей.
#### Подсказка
1. **Файлы**: `Controllers/StudentsController.cs`.
2. **Изменение**: В методе `GetStudent(int id)` уберите `AsNoTracking()`.
3. **Проверка**: В дебаге посмотрите `ChangeTracker.Entries()`.
#### Пример .http запросов
````http
GET https://localhost:5084/api/students/1
````
#### Чек‑лист
- [ ] При `AsNoTracking` объект не отслеживается, а при его удалении `ChangeTracker` не содержит записи.
- [ ] При отсутствии `AsNoTracking` можно обновить объект и вызвать `SaveChangesAsync()`.

---

### Задание 6 – Логирование SQL‑запросов
**Цель**: Включить вывод SQL‑команд в консоль для отладки.
#### Подсказка
1. **Файлы**: `appsettings.Development.json`.
2. **Настройка**:
```json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```
3. **Запуск**: `dotnet run`.
#### Проверка
Откройте консоль, выполните `GET https://localhost:5084/api/students` – в логе будет строка `SELECT * FROM Students …`.
#### Чек‑лист
- [ ] `appsettings.Development.json` содержит нужный уровень логирования.
- [ ] При запросе в Swagger SQL‑команда видна в консоли.

---

## Итоговое задание – Мини‑домен со всеми типами связей
**Цель**: Создать небольшой домен, включающий все типы связей, которые вы реализовали: *один‑ко‑многим*, *многие‑ко‑многим с дополнительным полем*, *многие‑ко‑многим без дополнительных полей*.
#### Подсказка
1. Создайте папку `MiniDomain` и добавьте модели: `Author`, `Book`, `Publisher`, `Review`.
2. Связи:
   * `Author -\u003e Book` (один‑ко‑многим)
   * `Book -\u003e Publisher` (многие‑ко‑одному)
   * `Book -\u003e Review` (многие‑ко‑многим с полем `Rating`)
3. **Fluent API** в `MiniDomainContext.cs`.
4. **Migrations**: `dotnet ef migrations add MiniDomainInit` – проверьте, что в миграции есть `CREATE TABLE`, `FOREIGN KEY` и `JOIN TABLE`.
5. **API**: Добавьте контроллеры `MiniDomain/BooksController` с методом `GET /books` и `Include` для авторов и издателей.
6. **Проверка**: `GET https://localhost:5084/api/books?include=Author,Publisher,Reviews` – убедитесь, что все связанные данные загружаются.
#### Чек‑лист
- [ ] В файле `MiniDomainContext.cs` заданы все `DbSet<T>`.
- [ ] `OnModelCreating` содержит конфигурацию всех связей.
- [ ] Миграция генерирует таблицы, FK и M:N таблицу с полем `Rating`.
- [ ] API возвращает полностью загруженные объекты.
- [ ] В Swagger есть эндпоинт `GET /api/books`.
- [ ] В консоли SQL логирование видно все запросы.
#### Итоговый файл схемы
```sql
CREATE TABLE Authors (Id INT PRIMARY KEY, Name NVARCHAR(200));
CREATE TABLE Publishers (Id INT PRIMARY KEY, Name NVARCHAR(200));
CREATE TABLE Books (Id INT PRIMARY KEY, Title NVARCHAR(200), AuthorId INT FOREIGN KEY REFERENCES Authors(Id), PublisherId INT FOREIGN KEY REFERENCES Publishers(Id));
CREATE TABLE Reviews (Id INT PRIMARY KEY, Content NVARCHAR(4000));
CREATE TABLE BookReview (BookId INT, ReviewId INT, Rating INT, PRIMARY KEY (BookId, ReviewId), FOREIGN KEY (BookId) REFERENCES Books(Id), FOREIGN KEY (ReviewId) REFERENCES Reviews(Id));
```