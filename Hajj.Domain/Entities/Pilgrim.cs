using Hajj.Domain.Enums;

namespace Hajj.Domain.Entities;

public class Pilgrim
{
    public Guid Id { get; set; }
    public string DisplayId { get; set; } = string.Empty; // e.g. HJ-2026-1001
    // Personal Info
    public string FullName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty; // المواليد
    public string PassportNumber { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public Guid? GroupId { get; set; } // Foreign Key to Group
    public Group? Group { get; set; } // Navigation property
    public string GroupMemberId { get; set; } = string.Empty; // رقم الخاص بالمجموعة
    
    // Accommodation & Travel
    public string HotelName { get; set; } = string.Empty;
    public string FloorNumber { get; set; } = string.Empty; // رقم الطابق
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty; // نوعية الغرفة: خاصة/عامة
    public string FlightNumber { get; set; } = string.Empty;
    public DateTime? ArrivalDate { get; set; } // تاريخ القدوم
    public DateTime? DepartureDate { get; set; } // تاريخ العودة

    // Health Info
    public BloodGroup BloodGroup { get; set; }
    public string? HealthNotes { get; set; }
    public string? CurrentMedications { get; set; }
    public PilgrimStatus CurrentStatus { get; set; } = PilgrimStatus.Safe;

    // Emergency Contact
    public string EmergencyContactName { get; set; } = string.Empty;
    public string KinshipRelation { get; set; } = string.Empty; // صلة القرابة
    public string EmergencyContactPhone { get; set; } = string.Empty;
    
    // Real-time Status (Internal)
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int BatteryLevel { get; set; } = 100;
    public string LocationName { get; set; } = string.Empty;

    // Auth & Tracking
    public string UniqueToken { get; set; } = string.Empty; // Token for QR Login
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation property for tracking history
    public ICollection<TrackingLog> TrackingLogs { get; set; } = new List<TrackingLog>();
}
