using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using webgyro.Data;
using webgyro.Models;

namespace webgyro.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SensorData> SensorData { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }

}
