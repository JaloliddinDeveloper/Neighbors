using Microsoft.EntityFrameworkCore;
using Neighbors.Models;

namespace Neighbors.Brokers.Storages
{
    public class StorageBroker : DbContext
    {
        private readonly IConfiguration configuration;

        public StorageBroker(IConfiguration configuration)
        {
            this.configuration = configuration;
            this.Database.Migrate();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connection =
                this.configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connection);
        }

        public DbSet<Village> Villages { get; set; }
        public DbSet<House> Houses { get; set; }
        public DbSet<Person> People { get; set; }
    }
}
