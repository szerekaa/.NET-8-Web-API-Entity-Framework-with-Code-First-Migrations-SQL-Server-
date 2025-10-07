using Microsoft.EntityFrameworkCore;
using SuperHeroApi_Dotnet8.Entities;

namespace SuperHeroApi_Dotnet8.Data
{
    public class DataContext : DbContext
    {

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {


        }

        //db table
        public DbSet<SuperHero> SuperHeroes { get; set; }

    }
}
