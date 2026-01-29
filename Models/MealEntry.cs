namespace MyFitnessPal.Models;

public class MealEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int FoodId { get; set; }
    public double Servings { get; set; }
    public MealType MealType { get; set; }
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    
    public User User { get; set; } = null!;
    public Food Food { get; set; } = null!;
}

public enum MealType
{
    Breakfast,
    Lunch,
    Dinner,
    Snack
}
