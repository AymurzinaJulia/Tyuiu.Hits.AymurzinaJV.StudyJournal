using Tyuiu.Hits.AymurzinaJV.StudyJournal.Components;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;
using Microsoft.EntityFrameworkCore;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IGradeService, GradeService>();
            builder.Services.AddDbContextFactory<JournalDbContext>(options => options.UseSqlite("Data Source=studyjournal-v2.db"));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
                await JournalSeed.InitializeAsync(db);
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            await app.RunAsync();
        }
    }
}
