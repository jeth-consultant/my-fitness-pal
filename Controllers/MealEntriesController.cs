using Microsoft.AspNetCore.Mvc;
using MyFitnessPal.DTOs;
using MyFitnessPal.Services;

namespace MyFitnessPal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MealEntriesController : ControllerBase
{
    private readonly IMealEntryService _mealEntryService;

    public MealEntriesController(IMealEntryService mealEntryService)
    {
        _mealEntryService = mealEntryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MealEntryDto>>> GetAll()
    {
        var entries = await _mealEntryService.GetAllAsync();
        return Ok(entries);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MealEntryDto>> GetById(int id)
    {
        var entry = await _mealEntryService.GetByIdAsync(id);
        if (entry == null) return NotFound();
        return Ok(entry);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<MealEntryDto>>> GetByUser(int userId)
    {
        var entries = await _mealEntryService.GetByUserIdAsync(userId);
        return Ok(entries);
    }

    [HttpGet("user/{userId}/date/{date}")]
    public async Task<ActionResult<IEnumerable<MealEntryDto>>> GetByUserAndDate(int userId, DateTime date)
    {
        var entries = await _mealEntryService.GetByUserAndDateAsync(userId, date);
        return Ok(entries);
    }

    [HttpPost]
    public async Task<ActionResult<MealEntryDto>> Create(CreateMealEntryDto dto)
    {
        var entry = await _mealEntryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MealEntryDto>> Update(int id, UpdateMealEntryDto dto)
    {
        var entry = await _mealEntryService.UpdateAsync(id, dto);
        if (entry == null) return NotFound();
        return Ok(entry);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mealEntryService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
