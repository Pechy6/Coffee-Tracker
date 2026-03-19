using CoffeeTracker.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoffeeTracker.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Coffee> Coffees { get; set; }
}