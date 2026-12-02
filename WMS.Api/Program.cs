using Mapster;
using Serilog;
using WMS.Api.Middleware;
using WMS.Api.Services;
using WMS.Application;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Infrastructure;
using WMS.Infrastructure.Data;
using Scalar.AspNetCore;
using WMS.Api.OpenApi;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

builder.Host.UseSerilog((context, loggerConfig) =>
{
    loggerConfig.ReadFrom.Configuration(context.Configuration);
});

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddMapster();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
await IdentitySeeder.SeedRolesAsync(app.Services);
if (app.Environment.IsDevelopment())
{
    await IdentitySeeder.SeedUserAsync(app.Services);
    app.MapOpenApi();
    app.MapScalarApiReference(options => options
        .WithTitle("WMS API")
        .AddPreferredSecuritySchemes(["Bearer"])
        .EnablePersistentAuthentication());
}


app.UseSerilogRequestLogging();
app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
