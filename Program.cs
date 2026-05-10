using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Repositories;
using Siemens.Internship2026.GradeBook.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IItemReader, ApiGradeRepository>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["GradesApiUrl"]!);
});
builder.Services.AddSingleton<IItemStatisticsCalculator, ItemStatisticsCalculator>();
builder.Services.AddSingleton<ILoggerService, ConsoleLoggerService>();
builder.Services.AddScoped<IGradeService, GradeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
