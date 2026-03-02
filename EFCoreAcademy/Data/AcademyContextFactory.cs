using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFCoreAcademy.Data;

// Нужна для dotnet ef и миграций: контекст создаётся без DI.
public class AcademyContextFactory : IDesignTimeDbContextFactory<AcademyContext>
{
    public AcademyContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AcademyContext>();
        optionsBuilder.UseSqlite("Data Source=academy.db");
        return new AcademyContext(optionsBuilder.Options);
    }
}
