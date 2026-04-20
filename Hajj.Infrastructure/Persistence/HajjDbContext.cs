using Hajj.Domain.Entities;
using Hajj.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Hajj.Domain.Enums;

namespace Hajj.Infrastructure.Persistence;

public class HajjDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public HajjDbContext(DbContextOptions<HajjDbContext> options) : base(options)
    {
    }

    public DbSet<Pilgrim> Pilgrims => Set<Pilgrim>();
    public DbSet<TrackingLog> TrackingLogs => Set<TrackingLog>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Supervisor> Supervisors => Set<Supervisor>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Pilgrim Configurations
        builder.Entity<Pilgrim>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.DisplayId).IsUnique();
            entity.HasIndex(e => e.UniqueToken).IsUnique();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PassportNumber).HasMaxLength(50);
            entity.Property(e => e.UniqueToken).IsRequired().HasMaxLength(100);
        });

        // Seed initial data
        builder.Entity<Pilgrim>().HasData(
            new Pilgrim { 
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), 
                DisplayId = "HJ-2026-1001", 
                FullName = "أحمد الراجحي", 
                PassportNumber = "A1234567", 
                Nationality = "سعودي", 
                FloorNumber = "4",
                GroupMemberId = "101",
                RoomType = "عامة",
                KinshipRelation = "ابن",
                CurrentStatus = PilgrimStatus.Safe, 
                LocationName = "منطقة الحرم", 
                Latitude = 21.4225, 
                Longitude = 39.8262, 
                BatteryLevel = 85, 
                UniqueToken = "token-1001",
                CreatedAt = new DateTime(2026, 4, 18, 12, 0, 0, DateTimeKind.Utc)
            },
            new Pilgrim { 
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), 
                DisplayId = "HJ-2026-1002", 
                FullName = "فاطمة منصور", 
                PassportNumber = "E2233445", 
                Nationality = "مصرية", 
                FloorNumber = "2",
                GroupMemberId = "205",
                RoomType = "خاصة",
                KinshipRelation = "زوج",
                CurrentStatus = PilgrimStatus.SOS, 
                LocationName = "العزيزية", 
                Latitude = 21.4089, 
                Longitude = 39.8587, 
                BatteryLevel = 12, 
                UniqueToken = "token-1002",
                CreatedAt = new DateTime(2026, 4, 18, 12, 0, 0, DateTimeKind.Utc)
            },
            new Pilgrim { 
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), 
                DisplayId = "HJ-2026-1003", 
                FullName = "يوسف الغامدي", 
                PassportNumber = "A9988776", 
                Nationality = "سعودي", 
                FloorNumber = "4",
                GroupMemberId = "102",
                RoomType = "عامة",
                KinshipRelation = "أخ",
                CurrentStatus = PilgrimStatus.Safe, 
                LocationName = "مشعر منى", 
                Latitude = 21.4133, 
                Longitude = 39.8933, 
                BatteryLevel = 95, 
                UniqueToken = "token-1003",
                CreatedAt = new DateTime(2026, 4, 18, 12, 0, 0, DateTimeKind.Utc)
            },
            new Pilgrim { 
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), 
                DisplayId = "HJ-2026-1004", 
                FullName = "محمد إبراهيم", 
                PassportNumber = "I5566778", 
                Nationality = "إندونيسي", 
                FloorNumber = "1",
                GroupMemberId = "301",
                RoomType = "عامة",
                KinshipRelation = "ابن",
                CurrentStatus = PilgrimStatus.LowBattery, 
                LocationName = "منطقة الحرم", 
                Latitude = 21.4235, 
                Longitude = 39.8272, 
                BatteryLevel = 5, 
                UniqueToken = "token-1004",
                CreatedAt = new DateTime(2026, 4, 18, 12, 0, 0, DateTimeKind.Utc)
            },
            new Pilgrim { 
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), 
                DisplayId = "HJ-2026-1005", 
                FullName = "زينب علي", 
                PassportNumber = "P4433221", 
                Nationality = "باكستانية", 
                FloorNumber = "2",
                GroupMemberId = "206",
                RoomType = "خاصة",
                KinshipRelation = "أب",
                CurrentStatus = PilgrimStatus.Safe, 
                LocationName = "العزيزية", 
                Latitude = 21.4079, 
                Longitude = 39.8597, 
                BatteryLevel = 60, 
                UniqueToken = "token-1005",
                CreatedAt = new DateTime(2026, 4, 18, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        // TrackingLog Configurations
        builder.Entity<TrackingLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Pilgrim)
                  .WithMany(p => p.TrackingLogs)
                  .HasForeignKey(e => e.PilgrimId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // NotificationLog Configurations
        builder.Entity<NotificationLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Body).IsRequired();
        });
    }
}
