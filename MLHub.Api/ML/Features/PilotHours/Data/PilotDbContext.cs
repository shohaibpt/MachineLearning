using Microsoft.EntityFrameworkCore;
using MLHub.Api.ML.Models;

namespace MLHub.Api.ML.Features.PilotHours.Data;

// Maps to the tables that already exist. The names are case-sensitive in PostgreSQL.
public class PilotDbContext : DbContext
{
    public PilotDbContext(DbContextOptions<PilotDbContext> options) : base(options) { }

    public DbSet<PilotEntity> Pilots => Set<PilotEntity>();
    public DbSet<PilotMissionEntity> PilotMissions => Set<PilotMissionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PilotEntity>(e =>
        {
            e.ToTable("Pilots");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
            e.Property(p => p.PilotNumber).HasColumnName("pilotNumber");
            e.Property(p => p.FullName).HasColumnName("fullName");
            e.HasIndex(p => p.PilotNumber).IsUnique();
        });

        modelBuilder.Entity<PilotMissionEntity>(e =>
        {
            e.ToTable("PilotMissions");
            e.HasKey(m => m.Id);
            e.Property(m => m.Id).UseIdentityAlwaysColumn();
            e.Property(m => m.PilotId).HasColumnName("pilotId");
            e.Property(m => m.DayFlyMinutes).HasColumnName("dayFlyMinutes");
            e.Property(m => m.MissionDate).HasColumnType("timestamp without time zone");
            e.HasOne(m => m.Pilot).WithMany(p => p.Missions).HasForeignKey(m => m.PilotId);
        });
    }
}
