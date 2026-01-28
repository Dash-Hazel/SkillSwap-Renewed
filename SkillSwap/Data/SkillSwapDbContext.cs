using Microsoft.EntityFrameworkCore;
using SkillSwap.Models;

namespace SkillSwap.Data
{
    public class SkillSwapDbContext : DbContext
    {

        public SkillSwapDbContext(DbContextOptions<SkillSwapDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<Skill> Skills { get; set; } = null!;
        public virtual DbSet<Request> Requests { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<User>()
               .HasMany(u => u.Skills)
               .WithOne(s => s.User)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<User>()
                .HasMany(u => u.Requests)
                .WithOne(r => r.Requester)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
