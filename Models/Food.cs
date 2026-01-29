namespace MyFitnessPal.Models;

public class Food
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public double Calories { get; set; }
    public double Protein { get; set; } // in grams
    public double Carbohydrates { get; set; } // in grams
    public double Fat { get; set; } // in grams
    public double ServingSize { get; set; } // in grams
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<MealEntry> MealEntries { get; set; } = new List<MealEntry>();
}
