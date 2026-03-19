using CoffeeTracker.Data;
using CoffeeTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeTracker.Controllers;

public class CoffeeController(ApplicationDbContext context) : Controller
{
    // GET
    public async Task<IActionResult> Index()
    {
        var coffees = await context.Coffees.ToListAsync();

        var coffeeViewModel = new CoffeeViewModel
        {
            Coffees = coffees,
            FavoriteCoffees = coffees.Where(c => c.IsFavorite).ToList(),
            TotalCount = coffees.Count,
            FavoriteCount = coffees.Count(c => c.IsFavorite)
        };
     return View(coffeeViewModel);   
    }
}