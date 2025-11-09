namespace PILOTWeb
{
  using Microsoft.AspNetCore.Builder;
  using Microsoft.Extensions.DependencyInjection;
  using Microsoft.Extensions.Hosting;

  using PILOTWeb.Data;
  using PILOTWeb.Data.Repositories;

  public class Program
  {
    public static void Main(string[] args)
    {
      var builder = WebApplication.CreateBuilder(args);

      // Add services
      builder.Services.AddControllersWithViews();
      builder.Services.AddSingleton<IDbConnectionFactory, SqlDbConnectionFactory>();
      builder.Services.AddScoped<AuditLogRepository>();
      builder.Services.AddScoped<RTXBehaviorRepository>();
      builder.Services.AddScoped<FunctionSkillsRepository>();
      builder.Services.AddScoped<RatingLevelsRepository>();

      var app = builder.Build();

      if (!app.Environment.IsDevelopment())
      {
        app.UseExceptionHandler("/Home/Error");
      }

      app.UseStaticFiles();
      app.UseRouting();

      app.MapControllerRoute(
          name: "default",
          pattern: "{controller=Home}/{action=Index}/{id?}"
      );

      app.Run();
    }
  }
}
