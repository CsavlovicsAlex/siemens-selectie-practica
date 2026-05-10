using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemReader _reader;
    private readonly IItemStatisticsCalculator _statisticsCalculator;
    private readonly ILoggerService _logger;
    private readonly IGradeService _gradeService;

    public ItemController(IItemReader reader, IItemStatisticsCalculator statisticsCalculator, ILoggerService logger, IGradeService gradeService)
    {
        _reader = reader;
        _statisticsCalculator = statisticsCalculator;
        _logger = logger;
        _gradeService = gradeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInfo("GET api/item called");

        var items = await _reader.GetAllAsync();
        var itemList = items.ToList();

        var stats = _statisticsCalculator.Calculate(itemList);

        _logger.LogInfo($"Returning {stats.TotalCount} items, average value: {stats.AverageValue}");

        return Ok(new
        {
            Data = itemList,
            Statistics = stats
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInfo($"GET api/item/{id} called");

        if (id <= 0)
        {
            _logger.LogWarning($"Invalid id: {id}");
            return BadRequest("Id must be a positive integer.");
        }

        var item = await _reader.GetByIdAsync(id);
        if (item == null)
        {
            _logger.LogWarning($"Item {id} not found");
            return NotFound($"Item with Id {id} was not found.");
        }

        return Ok(item);
    }

    [HttpGet("passing/{n}")]
    public async Task<IActionResult> GetTopPassing(int n)
    {
        _logger.LogInfo($"GET api/item/passing/{n} called");

        if (n <= 0)
        {
            _logger.LogWarning($"Invalid count: {n}");
            return BadRequest("Count must be a positive integer.");
        }

        var items = await _gradeService.GetTopPassingAsync(n);
        return Ok(items);
    }
}
