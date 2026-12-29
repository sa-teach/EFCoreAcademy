## 4. Миграции и провайдеры

### Что такое миграции
* Миграции – способ version‑контролировать схему БД.
* Каждый шаг описывается в классе миграции, который генерируется командой `dotnet ef migrations add`.
* Команда `dotnet ef database update` (или `Update-Database`) применяет накопленные миграции к реальной БД.

### `MigrateAsync()` в `Program.cs`
```csharp
await db.Database.MigrateAsync();
```
В ASP.NET Core это обычно вызывается в `EnsureDatabaseSeededAsync`, гарантируя, что БД будет готова перед обработкой запросов.

### Настройка провайдеров
В `Program.cs` подключаем нужный провайдер по значению из конфигурации:
```csharp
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
}
```
* **SQLite** – файл `academy.db`, простой для локального развития.
* **PostgreSQL** – продвинутый open‑source реляционный сервер.
* **SQL Server** – коммерческий продукт Microsoft.

### Почему миграции не переносимы между СУБД
* SQL, синтаксис и типы данных различаются.
* Например, `INTEGER PRIMARY KEY AUTOINCREMENT` в SQLite против `SERIAL` в PostgreSQL.
* Поэтому миграции, созданные под SQLite, не применимы к Postgres и наоборот.

### Практика
1. Создайте миграцию: `dotnet ef migrations add Init`.
2. Примените к выбранной БД: `dotnet ef database update`.
3. При смене провайдера создайте новую миграцию, потому что существующая может содержать синтаксис несовместимый с новой СУБД.

### Полезные ссылки
* [Миграции](https://learn.microsoft.com/ef/core/managing-schemas/migrations)
* [SQLite Provider](https://learn.microsoft.com/ef/core/providers/sqlite)
* [Npgsql Provider](https://learn.microsoft.com/ef/core/providers/pgsql)
 
### Структура папки Migrations
Папка `Migrations/` – это место, где EF Core хранит историю изменений схемы БД. Она состоит из трёх ключевых типов файлов:

| Файл | Что хранит | Как выглядит | Почему важно |
|------|------------|--------------|--------------|
| **XxxMigration.cs** | Класс миграции, описывающий изменение схемы. | см.ниже | Каждый вызов `dotnet ef migrations add` генерирует такой файл. Он содержит **Up** – набор операций, применяемых к БД, и **Down** – обратные операции.
| **ModelSnapshot.cs** | Отображает «снимок» текущей модели EF Core (DbContext + конфигурации). | Автоматически создаётся при первой миграции и обновляется с каждой новой миграцией. | EF Core использует снимок, чтобы понять, какие изменения были внесены с момента последней миграции, и сформировать корректный дифф. Без него `dotnet ef migrations add` может неверно сгенерировать код. Снимок облегчает миграцию при работе нескольких разработчиков – каждый раз, когда кто‑то добавляет миграцию, снимок синхронизируется.
| **.Designer.cs** | Комментарии и вспомогательные методы для миграций. | Не редактируется вручную.

```csharp
public partial class Init : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) { /* создаёт таблицы */ }
    protected override void Down(MigrationBuilder migrationBuilder) { /* удаляет таблицы */ }
}
```

#### Как работает `Up`/`Down`
* **Up** – выполняется при `dotnet ef database update`. Он описывает, какие таблицы, колонки, индексы, внешние ключи должны появиться.
* **Down** – используется, если нужно откатить миграцию (в командах `dotnet ef database update <имя‑прошлой‑миграции>`). Он описывает, как вернуть схему к предыдущему состоянию.




---

### Пошаговый алгоритм переключения проекта между провайдерами
Для нашего учебного проекта можно легко менять провайдер, меняя строку подключения и обновляя миграции. Ниже – полностью воспроизводимый процесс.

#### 1. Добавьте строки подключения в `appsettings.json`
```json
{
  "ConnectionStrings": {
    "Sqlite": "Data Source=academy.db;",
    "Postgres": "Host=localhost;Port=5432;Database=academy;Username=postgres;Password=yourpwd;",
    "SqlServer": "Server=localhost;Database=academy;Trusted_Connection=True;"
  },
  "DatabaseProvider": "Sqlite"
}
```
* `DatabaseProvider` – ключ, по которому `Program.cs` решает, какой провайдер подключить.

Для безопасной работы с паролями в продакшн среде рекомендуется использовать **dotnet user‑secrets** вместо хранения их в конфигурационных файлах. С помощью

```
dotnet user-secrets set ConnectionStrings:Postgres "Password=..."
```

можно хранить пароль в секрете и подключать его к конфигурации через

```csharp
builder.Configuration.AddUserSecrets<Program>();
```

#### 2. Убедитесь, что в `Program.cs` правильно подключается провайдер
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
            throw new InvalidOperationException("Unsupported database provider");
    }
});
```

#### 3. Запустите миграцию для выбранного провайдера
```bash
# 1. Сгенерируйте миграцию (если ещё нет)
dotnet ef migrations add Init --context AcademyContext

# 2. Примените её
dotnet ef database update --context AcademyContext
```
* Если миграция уже существует, но вы меняете провайдер, выполните:
```bash
dotnet ef migrations remove --context AcademyContext   # удалить последнюю миграцию
dotnet ef migrations add Init --context AcademyContext # создать новую для выбранного провайдера
dotnet ef database update --context AcademyContext
```
* Для чистой базы (если хотите начать с нуля) можно удалить файл `academy.db`/папку `Migrations/` и выполнить команду выше.

#### 4. Повторите шаги 2–3 при каждом изменении провайдера

---

### Почему миграции, созданные для SQLite, не работают на PostgreSQL/SQL Server
**Разница в синтаксисе и типах** – это главная причина. Ниже перечислены типичные несовместимости:

| SQLite | PostgreSQL | SQL Server | Пример в миграции | Как исправить |
|--------|------------|------------|-------------------|--------------|
| `INTEGER PRIMARY KEY AUTOINCREMENT` | `SERIAL` | `INT IDENTITY(1,1)` | В `CreateTable` используется `Sqlite: Autoincrement` | Заменить на `SqlServer: Identity` или `Npgsql: Serial` – EF Core автоматически генерирует правильный синтаксис, но миграция SQLite хранит конкретный атрибут.
| `TEXT` | `TEXT` | `NVARCHAR(MAX)` | Строковые колонки без длины | Добавить явный тип: `.HasColumnType("nvarchar(200)")` |
| `DATETIME` | `TIMESTAMP` | `DATETIME2` | Форматы дат | Установить `HasColumnType("datetime2")` |
| `INTEGER` | `INTEGER` | `INT` | Для целочисленных полей | Указать `HasColumnType("int")` |

#### Правильный порядок пересоздания миграций
1. **Удалите** последнюю миграцию (`dotnet ef migrations remove`).
2. **Обновите** строку подключения в `appsettings.json` и `Program.cs` к нужному провайдеру.
3. **Сгенерируйте** новую миграцию с `dotnet ef migrations add Init` – EF Core сгенерирует миграцию, учитывающую типы и синтаксис конкретного провайдера.
4. **Примените** миграцию (`dotnet ef database update`).

Таким образом вы гарантируете, что миграция будет корректно работать на выбранном СУБД.

---

### Полезные ссылки (дополнительно)
* [Поддерживаемые провайдеры](https://learn.microsoft.com/ru-ru/ef/core/providers/)
* [Миграции: полное руководство](https://learn.microsoft.com/ru-ru/ef/core/managing-schemas/migrations)
* [Автогенерация SQL‑конструкций](https://learn.microsoft.com/ru-ru/ef/core/modeling/inheritance#sql-provider-specific-commands)
* [Миграции и откат](https://learn.microsoft.com/ru-ru/ef/core/managing-schemas/migrations#migrations-and-rollbacks)
* [SqlServer Provider](https://learn.microsoft.com/ef/core/providers/sql-server)