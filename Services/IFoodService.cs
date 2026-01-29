using MyFitnessPal.DTOs;

namespace MyFitnessPal.Services;

public interface IFoodService
{
    Task<IEnumerable<FoodDto>> GetAllAsync();
    Task<FoodDto?> GetByIdAsync(int id);
    Task<IEnumerable<FoodDto>> SearchAsync(string query);
    Task<FoodDto> CreateAsync(CreateFoodDto dto);
    Task<FoodDto?> UpdateAsync(int id, UpdateFoodDto dto);
    Task<bool> DeleteAsync(int id);
}
