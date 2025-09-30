

using Electronic.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Electronic.DAL.Context
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Devices> Devices { get; set; } = null!;
        public DbSet<DeviceCategories> DeviceCategories { get; set; } = null!;
        public DbSet<PropertyItems> PropertyItems { get; set; } = null!;
        public DbSet<DevicePropertyValue> DevicePropertyValues { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Devices>()
                .HasOne(d => d.DeviceCategory)
                .WithMany(dc => dc.Devices)
                .HasForeignKey(d => d.DeviceCategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DevicePropertyValue>()
                .HasOne(dpv => dpv.Device)
                .WithMany(d => d.DevicePropertyValues)
                .HasForeignKey(dpv => dpv.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DevicePropertyValue>()
                .HasOne(dpv => dpv.PropertyItem)
                .WithMany(pi => pi.DevicePropertyValues)
                .HasForeignKey(dpv => dpv.PropertyItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeviceCategories>()
                .HasMany(dc => dc.PropertyItems)
                .WithMany(pi => pi.DeviceCategories)
                .UsingEntity(j => j.ToTable("CategoryPropertyItems"));

        }
    }
}
