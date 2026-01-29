namespace MyFitnessPal.DTOs;

public record FoodDto(int Id, string Name, string Brand, double Calories, double Protein, double Carbohydrates, double Fat, double ServingSize);

public record CreateFoodDto(string Name, string Brand, double Calories, double Protein, double Carbohydrates, double Fat, double ServingSize);

public record UpdateFoodDto(string? Name, string? Brand, double? Calories, double? Protein, double? Carbohydrates, double? Fat, double? ServingSize);
