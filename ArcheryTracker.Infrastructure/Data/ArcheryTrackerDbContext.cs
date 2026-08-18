using ArcheryTracker.ApplicationCore.Entities;
using ArcheryTracker.ApplicationCore.Models;

namespace ArcheryTracker.Infrastructure.Data;

public class ArcheryTrackerDbContext : DbContext
{
    public ArcheryTrackerDbContext(DbContextOptions<ArcheryTrackerDbContext> options)
    : base(options) { }

    public DbSet<Archer> Archers => Set<Archer>();
    public DbSet<End> Ends => Set<End>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ScoringSession>()
            .HasOne(s => s.Archer)
            .WithMany(a => a.Sessions)
            .HasForeignKey(s => s.ArcherId);

        base.OnModelCreating(builder);
    }
}