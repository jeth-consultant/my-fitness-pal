using Microsoft.EntityFrameworkCore;
using MyFitnessPal.Data;
using MyFitnessPal.DTOs;
using MyFitnessPal.Models;

namespace MyFitnessPal.Services;

public class FoodService : IFoodService
{
    private readonly ApplicationDbContext _context;

    public FoodService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FoodDto>> GetAllAsync()
    {
        return await _context.Foods
            .Select(f => new FoodDto(f.Id, f.Name, f.Brand, f.Calories, f.Protein, f.Carbohydrates, f.Fat, f.ServingSize))
            .ToListAsync();
    }

    public async Task<FoodDto?> GetByIdAsync(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food == null) return null;

        return new FoodDto(food.Id, food.Name, food.Brand, food.Calories, food.Protein, food.Carbohydrates, food.Fat, food.ServingSize);
    }

    public async Task<IEnumerable<FoodDto>> SearchAsync(string query)
    {
        return await _context.Foods
            .Where(f => f.Name.ToLower().Contains(query.ToLower()) || f.Brand.ToLower().Contains(query.ToLower()))
            .Select(f => new FoodDto(f.Id, f.Name, f.Brand, f.Calories, f.Protein, f.Carbohydrates, f.Fat, f.ServingSize))
            .ToListAsync();
    }

    public async Task<FoodDto> CreateAsync(CreateFoodDto dto)
    {
        var food = new Food
        {
            Name = dto.Name,
            Brand = dto.Brand,
            Calories = dto.Calories,
            Protein = dto.Protein,
            Carbohydrates = dto.Carbohydrates,
            Fat = dto.Fat,
            ServingSize = dto.ServingSize
        };

        _context.Foods.Add(food);
        await _context.SaveChangesAsync();

        return new FoodDto(food.Id, food.Name, food.Brand, food.Calories, food.Protein, food.Carbohydrates, food.Fat, food.ServingSize);
    }

    public async Task<FoodDto?> UpdateAsync(int id, UpdateFoodDto dto)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food == null) return null;

        if (dto.Name != null) food.Name = dto.Name;
        if (dto.Brand != null) food.Brand = dto.Brand;
        if (dto.Calories.HasValue) food.Calories = dto.Calories.Value;
        if (dto.Protein.HasValue) food.Protein = dto.Protein.Value;
        if (dto.Carbohydrates.HasValue) food.Carbohydrates = dto.Carbohydrates.Value;
        if (dto.Fat.HasValue) food.Fat = dto.Fat.Value;
        if (dto.ServingSize.HasValue) food.ServingSize = dto.ServingSize.Value;

        await _context.SaveChangesAsync();

        return new FoodDto(food.Id, food.Name, food.Brand, food.Calories, food.Protein, food.Carbohydrates, food.Fat, food.ServingSize);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food == null) return false;

        _context.Foods.Remove(food);
        await _context.SaveChangesAsync();
        return true;
    }
}
