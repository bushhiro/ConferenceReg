using System.Text.Json.Serialization;
using ConferenceReg.Infrastructure.Data;
using ConferenceReg.Infrastructure.Repository;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Database")
    ?? "Data Source=ConferenceReg.db";
var connectionStringBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(connectionStringBuilder.DataSource))
{
    connectionStringBuilder.DataSource = Path.Combine(
        builder.Environment.ContentRootPath, connectionStringBuilder.DataSource);
}
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlite(connectionStringBuilder.ToString()));

builder.Services.AddScoped<ConferenceRepository>();
builder.Services.AddScoped<ParticipantRepository>();
builder.Services.AddScoped<RegistrationRepository>();
builder.Services.AddScoped<ReportRepository>();

// CORS: разрешить обращения из Blazor-приложения, запущенного на localhost (любой порт).
// Для публикации приложения в интернете список адресов нужно ограничить через WithOrigins(...)
builder.Services.AddCors(options =>
    options.AddPolicy("Front", policy => policy
        .SetIsOriginAllowed(origin => new Uri(origin).IsLoopback)
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

// Подготовка базы данных при запуске: если в проекте Infrastructure есть миграции,
// они применяются; иначе файл базы данных создаётся по модели данных.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<Context>();
    if (context.Database.GetMigrations().Any())
    {
        context.Database.Migrate();
    }
    else
    {
        context.Database.EnsureCreated();
    }
    app.Logger.LogInformation("База данных SQLite: {Path}", context.Database.GetDbConnection().DataSource);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Front");
app.UseAuthorization();
app.MapControllers();

app.Run();
