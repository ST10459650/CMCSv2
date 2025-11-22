using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace CMCSv2.Data
{
    public class CMCSContextFactory : IDesignTimeDbContextFactory<CMCSContext>
    {
        public CMCSContext CreateDbContext(string[] args)
        {
            // Build config from appsettings.json
            IConfigurationRoot config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
            
            //Get that connection string
            var optionsBuilder = new DbContextOptionsBuilder<CMCSContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=CMCS_DB;Trusted_Connection=True;MultipleActiveResultSets=true");
            return new CMCSContext(optionsBuilder.Options);
        }
    }
}
