using CoffeeTracker.Models.Entities;

namespace CoffeeTracker.Models.ViewModels;

public class CoffeeViewModel
{
    public List<Coffee> Coffees { get; set; } = new();
    public List<Coffee> FavoriteCoffees { get; set; } = new();
    
    public int TotalCount { get; set; }
    public int FavoriteCount { get; set; }

}