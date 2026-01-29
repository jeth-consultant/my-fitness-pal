namespace MyFitnessPal.DTOs;

public record UserDto(int Id, string Name, string Email, double Weight, double Height, int DailyCalorieGoal);

public record CreateUserDto(string Name, string Email, double Weight, double Height, int DailyCalorieGoal);

public record UpdateUserDto(string? Name, string? Email, double? Weight, double? Height, int? DailyCalorieGoal);
