using HumidityMonitoring.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HumidityMonitoring.Infrastructure.Data;

public class HumidityDbContext : DbContext
{
    public HumidityDbContext(DbContextOptions<HumidityDbContext> options)
        : base(options)
    {
    }

    public DbSet<HumidityDevice> HumidityDevices { get; set; }

    public DbSet<HumidityMeasurement> HumidityMeasurements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HumidityDevice>()
            .HasMany(device => device.Measurements)
            .WithOne(measurement => measurement.HumidityDevice)
            .HasForeignKey(measurement => measurement.HumidityDeviceId);
    }
}



