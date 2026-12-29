# EFCoreAcademy

![Build](https://github.com/sa-teach/EFCoreAcademy/actions/workflows/build.yml/badge.svg)

## О проекте

Учебный проект и стартовый шаблон на **ASP.NET Core Web API / .NET 10**, созданный для практики работы с **Entity Framework Core**. В репозитории реализованы все три типа связей (1:1, 1:N, M:N) и демонстрация переключения между **SQLite** (по умолчанию), **PostgreSQL** (Npgsql) и **SQL Server**.

## Стек технологий

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite (по умолчанию)
- PostgreSQL (Npgsql)
- SQL Server

## Структура репозитория

```
EFCoreAcademy/
├── .github/                # CI/CD конфигурации
├── docs/                   # Учебные материалы
├── Data/
│   ├── Configurations/     # Fluent‑API конфигурации сущностей
│   ├── AcademyContext.cs
│   └── AcademyContextFactory.cs
├── Controllers/            # API‑контроллеры
├── Models/                 # Сущности модели
├── Migrations/             # Миграции EF Core
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── launchSettings.json
```

## Быстрый старт

1. **Клонирование**
   ```bash
   git clone https://github.com/sa-teach/EFCoreAcademy.git
   cd EFCoreAcademy
   ```

2. **Сборка**
   ```bash
   dotnet restore
   dotnet build --configuration Release
   ```

3. **Запуск**
   ```bash
   dotnet run
   ```
   После запуска откройте Swagger UI по адресу `https://localhost:<port>/swagger` (порт смотрите в выводе консоли) или используйте файл `EFCoreAcademy.http` из Visual Studio.

4. **Переключение провайдера**
   Измените строку подключения в `appsettings.json` и ключ `DatabaseProvider` (Sqlite/Postgres/SqlServer). После этого выполните `dotnet ef database update` или перезапустите приложение.

## Учебные материалы

| Файл | Что в нём |
|------|-----------|
| `docs/01-orm-and-efcore-basics.md` | Введение в ORM, EF Core и базовые операции `DbContext` |
| `docs/02-relationships-and-fluent-api.md` | Обзор связей 1:1, 1:N, M:N и Fluent‑API |
| `docs/03-loading-and-queries.md` | Работа с запросами, загрузка данных и стратегии загрузки |
| `docs/04-migrations-and-providers.md` | Миграции, переключение между SQLite/PostgreSQL/SQL Server |
| `docs/05-practice-tasks.md` | Практические задания и чек‑лист |

## Настройка репозитория на GitHub

- **Description**: Учебный проект ASP.NET Core Web API с EF Core 10, демонстрирующий миграции и три типа связей.
- **Topics**: dotnet, aspnet-core, ef-core, web-api, sqlite, postgres, sql-server, entity-framework

---

*Готовы к практикам? Переходите к `docs/` и начните изучать!*