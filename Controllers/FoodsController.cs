using Microsoft.AspNetCore.Mvc;
using MyFitnessPal.DTOs;
using MyFitnessPal.Services;

namespace MyFitnessPal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodsController : ControllerBase
{
    private readonly IFoodService _foodService;

    public FoodsController(IFoodService foodService)
    {
        _foodService = foodService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodDto>>> GetAll()
    {
        var foods = await _foodService.GetAllAsync();
        return Ok(foods);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FoodDto>> GetById(int id)
    {
        var food = await _foodService.GetByIdAsync(id);
        if (food == null) return NotFound();
        return Ok(food);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<FoodDto>>> Search([FromQuery] string query)
    {
        var foods = await _foodService.SearchAsync(query);
        return Ok(foods);
    }

    [HttpPost]
    public async Task<ActionResult<FoodDto>> Create(CreateFoodDto dto)
    {
        var food = await _foodService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = food.Id }, food);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FoodDto>> Update(int id, UpdateFoodDto dto)
    {
        var food = await _foodService.UpdateAsync(id, dto);
        if (food == null) return NotFound();
        return Ok(food);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _foodService.DeleteAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
