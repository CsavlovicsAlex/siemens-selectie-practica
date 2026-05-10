using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IItemReader _reader;

    public GradeService(IItemReader reader)
    {
        _reader = reader;
    }

    public async Task<IEnumerable<Item>> GetTopPassingAsync(int n)
    {
        var items = await _reader.GetAllAsync();
        return items.Where(i => i.IsActive && i.Value >= 5).Take(n);
    }
}
