using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CrmContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("CrmDBcs")));


var app = builder.Build();

// Применение миграции на старте
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var db = services.GetRequiredService<CrmContext>();
        await db.Database.MigrateAsync();
        Console.WriteLine("Миграция применена");
    }
    catch(Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex}");
    }
}







app.MapGet("/", () => "Hello World!");
app.MapMoviesEndpoint();







app.Run();