using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class ItemStatisticsCalculator : IItemStatisticsCalculator
{
    public ItemStatistics Calculate(IEnumerable<Item> items)
    {
        var itemList = items.ToList();
        return new ItemStatistics
        {
            TotalCount = itemList.Count,
            AverageValue = itemList.Any() ? itemList.Average(i => i.Value) : 0,
            RetrievedAt = DateTime.UtcNow
        };
    }
}