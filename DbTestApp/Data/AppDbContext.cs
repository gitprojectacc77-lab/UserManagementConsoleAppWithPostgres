using Microsoft.EntityFrameworkCore;



namespace DbTestApp.Data
{
    // This class is the bridge between C# code and the PostgreSQL database
    public class AppDbContext : DbContext
    {
        // This property represents the "Users" table in the database
        public DbSet<User> Users { get; set; }

       
        private const string ConnStr =
            "Host=localhost;Port=5432;Database=testdb;Username=postgres;Password=Tnlax4491";

        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseNpgsql(ConnStr);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Make Email unique
            modelBuilder.Entity<User>()
                        .HasIndex(u => u.Email)
                        .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
