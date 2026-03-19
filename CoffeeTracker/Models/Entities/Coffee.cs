namespace CoffeeTracker.Models.Entities;

public class Coffee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public int Strenght { get; set; }
    public bool IsFavorite { get; set; }
}