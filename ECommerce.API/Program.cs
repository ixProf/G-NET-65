using ECommerce.API.Extensions;
using ECommerce.Application;
using ECommerce.Application.Profiles;
using ECommerce.Application.Profiles;
using ECommerce.Infrastructure;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.Configure<PictureUrlResolver.UrlSettings>(builder.Configuration.GetSection("UrlSettings"));
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

await app.SeedAndMigrationDataAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ECommerce API v1");
        options.RoutePrefix = "swagger";   // الرابط: /swagger
    });
}

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Files")),
    RequestPath = new PathString("/Files")
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();