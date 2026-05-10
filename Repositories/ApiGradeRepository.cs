using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class ApiGradeRepository : IItemReader
{
    private readonly HttpClient _httpClient;

    public ApiGradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Item>>("") ?? [];
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        var items = await GetAllAsync();
        return items.FirstOrDefault(i => i.Id == id);
    }
}
