using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ConsoleApp45.Models;

namespace ConsoleApp45.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Car> Cars { get; set; }
    }
}
