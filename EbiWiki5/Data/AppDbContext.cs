using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserAccount>().HasData(
                //need to hash the password in the future using bcyrpt
                new UserAccount { Id = 1, Email = "test@Example.com", Password = "Admin123" }
             );
        }

        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Pages> Pages { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Systems> Systems { get; set; }
    }
}
