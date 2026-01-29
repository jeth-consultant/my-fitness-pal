namespace MyFitnessPal.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public double Weight { get; set; } // in kg
    public double Height { get; set; } // in cm
    public int DailyCalorieGoal { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<MealEntry> MealEntries { get; set; } = new List<MealEntry>();
}
