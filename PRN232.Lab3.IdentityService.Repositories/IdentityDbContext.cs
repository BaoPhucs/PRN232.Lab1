using Microsoft.EntityFrameworkCore;
using PRN232.Lab3.IdentityService.Repositories.Entity;

namespace PRN232.Lab3.IdentityService.Repositories
{
    public class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany()
                .HasForeignKey(rt => rt.UserId);

            // Seed: admin/123456, user/123456 (BCrypt hashed, work factor 11)
            var users = new List<User>
            {
                new User { UserId = 1, Username = "admin", PasswordHash = "$2a$11$LLoaI3Eek/TTg.PYhVTnMeYTwzk31EGz154qY48IoBJd.FP6QJrsi", Role = "Admin" },
                new User { UserId = 2, Username = "user", PasswordHash = "$2a$11$LLoaI3Eek/TTg.PYhVTnMeYTwzk31EGz154qY48IoBJd.FP6QJrsi", Role = "User" }
            };
            modelBuilder.Entity<User>().HasData(users);
        }
    }
}
