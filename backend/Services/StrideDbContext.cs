using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Stride.Models;

namespace Stride.Services;

public class StrideDbContext : IdentityDbContext<ApplicationUser>
{
    public StrideDbContext(DbContextOptions<StrideDbContext> options) : base(options)
    {
    }

    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<ScheduledSession> ScheduledSessions => Set<ScheduledSession>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Skill>()
            .HasOne(s => s.User)
            .WithMany(u => u.Skills)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ScheduledSession>()
            .HasOne(ss => ss.Skill)
            .WithMany(s => s.ScheduledSessions)
            .HasForeignKey(ss => ss.SkillId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ScheduledSession>()
            .HasOne(ss => ss.User)
            .WithMany(u => u.ScheduledSessions)
            .HasForeignKey(ss => ss.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
