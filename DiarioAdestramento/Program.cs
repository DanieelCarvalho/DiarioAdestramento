using DiarioAdestramento.Context;
using DiarioAdestramento.Extensions.ApplicationBuilderExtensions;
using DiarioAdestramento.Extensions.AppServicesExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.AddApiSwagger()
       .AddControllers()
       .AddPersistence()
       .AddRepositories()
       .AddExternalServices();


var app = builder.Build();

if (app.Configuration.GetValue<bool>("ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseExceptionHandling()
    .UseSwaggerMiddleware()
    .UseAppCors();


app.UseHttpsRedirection();

app.UseAuthorization();
app.MapIdentityApi<IdentityUser>();
app.MapControllers();

app.Run();
