using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.SqlServer;
namespace Task4
{
    public class AppDbContext  :DbContext
    {
        public DbSet<CacheItem> CacheItems { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CacheDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}


