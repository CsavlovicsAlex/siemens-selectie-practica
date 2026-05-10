using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Interfaces;

public interface IItemStatisticsCalculator
{
    ItemStatistics Calculate(IEnumerable<Item> items);
}