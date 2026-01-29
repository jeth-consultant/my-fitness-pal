using MyFitnessPal.DTOs;

namespace MyFitnessPal.Services;

public interface IMealEntryService
{
    Task<IEnumerable<MealEntryDto>> GetAllAsync();
    Task<IEnumerable<MealEntryDto>> GetByUserIdAsync(int userId);
    Task<IEnumerable<MealEntryDto>> GetByUserAndDateAsync(int userId, DateTime date);
    Task<MealEntryDto?> GetByIdAsync(int id);
    Task<MealEntryDto> CreateAsync(CreateMealEntryDto dto);
    Task<MealEntryDto?> UpdateAsync(int id, UpdateMealEntryDto dto);
    Task<bool> DeleteAsync(int id);
}
