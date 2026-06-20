using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideService.Infra.Data
{
    public class RideServiceDbContextFactory : IDesignTimeDbContextFactory<RideDbContext>
    {
        RideDbContext IDesignTimeDbContextFactory<RideDbContext>.CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RideDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RideServiceDb;Trusted_Connection=True;");

            return new RideDbContext(optionsBuilder.Options);
        }
    }
}
