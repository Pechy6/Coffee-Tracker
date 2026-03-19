using CoffeeTracker.Models.Entities;

namespace CoffeeTracker.Data;

public class SeedData
{
    public static void Initialize(ApplicationDbContext context, bool forceReset = false)
    {
        if (forceReset)
        {
            context.Coffees.RemoveRange(context.Coffees);
            context.SaveChanges();
        }
        
        if (context.Coffees.Any())
        {
            return;
        }
        
        context.Coffees.AddRange(new Coffee
        {
            Name = "Cappuccino",
            Origin = "Italy",
            Strenght = 1,
            IsFavorite = true
        },
            new Coffee
            {
                Name = "Latte",
                Origin = "Italy",
                Strenght = 2,
                IsFavorite = false
            },
            new Coffee
            {
                Name = "Espresso",
                Origin = "Italy",
                Strenght = 4,
                IsFavorite = true
            },
            new Coffee
            {
                Name = "Americano",
                Origin = "USA",
                Strenght = 3,
                IsFavorite = true
            },
            new Coffee
            {
                Name = "Flat White",
                Origin = "New Zeland",
                Strenght = 5,
                IsFavorite = false
            }
            );
        
        context.SaveChanges();
    }
    
}