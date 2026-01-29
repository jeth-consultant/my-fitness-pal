using Microsoft.EntityFrameworkCore;
using MyFitnessPal.Data;
using MyFitnessPal.DTOs;
using MyFitnessPal.Models;

namespace MyFitnessPal.Services;

public class MealEntryService : IMealEntryService
{
    private readonly ApplicationDbContext _context;

    public MealEntryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MealEntryDto>> GetAllAsync()
    {
        return await _context.MealEntries
            .Include(m => m.Food)
            .Select(m => new MealEntryDto(
                m.Id, m.UserId, m.FoodId, m.Food.Name, m.Servings, m.MealType,
                m.Food.Calories * m.Servings, m.LoggedAt))
            .ToListAsync();
    }

    public async Task<IEnumerable<MealEntryDto>> GetByUserIdAsync(int userId)
    {
        return await _context.MealEntries
            .Include(m => m.Food)
            .Where(m => m.UserId == userId)
            .Select(m => new MealEntryDto(
                m.Id, m.UserId, m.FoodId, m.Food.Name, m.Servings, m.MealType,
                m.Food.Calories * m.Servings, m.LoggedAt))
            .ToListAsync();
    }

    public async Task<IEnumerable<MealEntryDto>> GetByUserAndDateAsync(int userId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        return await _context.MealEntries
            .Include(m => m.Food)
            .Where(m => m.UserId == userId && m.LoggedAt >= startOfDay && m.LoggedAt < endOfDay)
            .Select(m => new MealEntryDto(
                m.Id, m.UserId, m.FoodId, m.Food.Name, m.Servings, m.MealType,
                m.Food.Calories * m.Servings, m.LoggedAt))
            .ToListAsync();
    }

    public async Task<MealEntryDto?> GetByIdAsync(int id)
    {
        var entry = await _context.MealEntries
            .Include(m => m.Food)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (entry == null) return null;

        return new MealEntryDto(
            entry.Id, entry.UserId, entry.FoodId, entry.Food.Name, entry.Servings, entry.MealType,
            entry.Food.Calories * entry.Servings, entry.LoggedAt);
    }

    public async Task<MealEntryDto> CreateAsync(CreateMealEntryDto dto)
    {
        var entry = new MealEntry
        {
            UserId = dto.UserId,
            FoodId = dto.FoodId,
            Servings = dto.Servings,
            MealType = dto.MealType
        };

        _context.MealEntries.Add(entry);
        await _context.SaveChangesAsync();

        await _context.Entry(entry).Reference(m => m.Food).LoadAsync();

        return new MealEntryDto(
            entry.Id, entry.UserId, entry.FoodId, entry.Food.Name, entry.Servings, entry.MealType,
            entry.Food.Calories * entry.Servings, entry.LoggedAt);
    }

    public async Task<MealEntryDto?> UpdateAsync(int id, UpdateMealEntryDto dto)
    {
        var entry = await _context.MealEntries
            .Include(m => m.Food)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (entry == null) return null;

        if (dto.Servings.HasValue) entry.Servings = dto.Servings.Value;
        if (dto.MealType.HasValue) entry.MealType = dto.MealType.Value;

        await _context.SaveChangesAsync();

        return new MealEntryDto(
            entry.Id, entry.UserId, entry.FoodId, entry.Food.Name, entry.Servings, entry.MealType,
            entry.Food.Calories * entry.Servings, entry.LoggedAt);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entry = await _context.MealEntries.FindAsync(id);
        if (entry == null) return false;

        _context.MealEntries.Remove(entry);
        await _context.SaveChangesAsync();
        return true;
    }
}
