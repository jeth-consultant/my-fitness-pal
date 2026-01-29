using MyFitnessPal.Models;

namespace MyFitnessPal.DTOs;

public record MealEntryDto(int Id, int UserId, int FoodId, string FoodName, double Servings, MealType MealType, double TotalCalories, DateTime LoggedAt);

public record CreateMealEntryDto(int UserId, int FoodId, double Servings, MealType MealType);

public record UpdateMealEntryDto(double? Servings, MealType? MealType);
