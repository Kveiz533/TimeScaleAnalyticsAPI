using Microsoft.EntityFrameworkCore;
using TSA.Infrastructure.Persistence.Entities;

namespace TSA.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<MetricEntity> Values { get; set; }
    
    public DbSet<ResultEntity> Results { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MetricEntity>()
            .HasIndex(metricEntity => metricEntity.FileName);
        
        modelBuilder.Entity<ResultEntity>()
            .HasIndex(resultEntity => resultEntity.FileName);
            
        modelBuilder.Entity<MetricEntity>()
            .Property(metricEntity => metricEntity.Date)
            .HasColumnType("timestamp with time zone");
    }
}