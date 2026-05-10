using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Services;

public class ConsoleLoggerService : ILoggerService
{
    public void LogInfo(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.UtcNow}: {message}");
    }

    public void LogWarning(string message)
    {
        Console.WriteLine($"[WARNING] {DateTime.UtcNow}: {message}");
    }
}