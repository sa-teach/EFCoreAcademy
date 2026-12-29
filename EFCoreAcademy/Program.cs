using Microsoft.EntityFrameworkCore;
using EFCoreAcademy.Data;
using EFCoreAcademy.Models;

namespace EFCoreAcademy
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AcademyContext>(options =>
            {
                var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider");
                switch (databaseProvider)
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

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapGet("/swagger", () => Results.Content(
                    """
                    <!DOCTYPE html>
                    <html><head><meta charset="utf-8"/>
                    <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css"/></head>
                    <body><div id="swagger-ui"></div>
                    <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
                    <script>SwaggerUIBundle({ url: '/openapi/v1.json', dom_id: '#swagger-ui' });</script>
                    </body></html>
                    """, "text/html"));
            }

            await EnsureDatabaseSeededAsync(app.Services);

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }

        private static async Task EnsureDatabaseSeededAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AcademyContext>();

            await db.Database.MigrateAsync();

            if (await db.Students.AnyAsync())
                return;

            var course1 = new Course { Name = "Программирование .NET", Description = "C# и ASP.NET Core" };
            var course2 = new Course { Name = "Базы данных", Description = "SQL и EF Core" };
            db.Courses.AddRange(course1, course2);
            await db.SaveChangesAsync();

            var subject1 = new Subject { Name = "C#", Credits = 4 };
            var subject2 = new Subject { Name = "Entity Framework Core", Credits = 3 };
            var subject3 = new Subject { Name = "SQL", Credits = 3 };
            db.Subjects.AddRange(subject1, subject2, subject3);
            await db.SaveChangesAsync();

            var student1 = new Student
            {
                Name = "Иван Петров",
                Email = "ivan@academy.local",
                CourseId = course1.Id,
                Profile = new StudentProfile { Bio = "Увлекаюсь backend.", DateOfBirth = new DateOnly(2000, 5, 15) }
            };
            var student2 = new Student
            {
                Name = "Мария Сидорова",
                Email = "maria@academy.local",
                CourseId = course1.Id
            };
            var student3 = new Student
            {
                Name = "Алексей Козлов",
                Email = "alexey@academy.local",
                CourseId = course2.Id,
                Profile = new StudentProfile { Bio = "Интересуюсь БД." }
            };

            student1.Subjects.Add(subject1);
            student1.Subjects.Add(subject2);
            student2.Subjects.Add(subject1);
            student3.Subjects.Add(subject2);
            student3.Subjects.Add(subject3);

            db.Students.AddRange(student1, student2, student3);
            await db.SaveChangesAsync();
        }
    }
}
