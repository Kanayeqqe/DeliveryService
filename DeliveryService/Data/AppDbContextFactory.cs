using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryService.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        // ЭТОТ ФАЙЛ НУЖНО УДАЛИТЬ НА РЕЛИЗЕ
        public AppDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
<<<<<<< HEAD
            optionsBuilder.UseNpgsql(Environment.GetEnvironmentVariable("DB_CONNECTION") ?? config.GetConnectionString("Default"));
=======
            optionsBuilder.UseNpgsql(config.GetConnectionString("Default"));
>>>>>>> 584b0cffd0c534bd2ab9d3703462d9dec53bbc9b

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
