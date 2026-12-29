using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EFCoreAcademy.Data;

// Нужна для dotnet ef и миграций: контекст создаётся без DI.
public class AcademyContextFactory : IDesignTimeDbContextFactory<AcademyContext>
{
    public AcademyContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AcademyContext>();
        var provider = configuration.GetValue<string>("DatabaseProvider");
        switch (provider)
        {
            case "Sqlite":
                optionsBuilder.UseSqlite(configuration.GetConnectionString("Sqlite"));
                break;
            case "Postgres":
                optionsBuilder.UseNpgsql(configuration.GetConnectionString("Postgres"));
                break;
            case "SqlServer":
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("SqlServer"));
                break;
            default:
                optionsBuilder.UseSqlite(configuration.GetConnectionString("Sqlite"));
                break;
        }
        return new AcademyContext(optionsBuilder.Options);

    }
}
