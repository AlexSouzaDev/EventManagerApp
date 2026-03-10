using System.ComponentModel.DataAnnotations;

namespace EventManagerApp.Models;

public class EventModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Event date is required.")]
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7);

    [Required(ErrorMessage = "Location is required.")]
    public string Location { get; set; } = string.Empty;

    [Range(1, 10000, ErrorMessage = "Capacity must be between 1 and 10,000.")]
    public int Capacity { get; set; } = 100;

    public string Category { get; set; } = "Conference";

    public List<string> Tags { get; set; } = new();

    public bool IsPublished { get; set; } = false;

    public List<AttendeeRecord> Attendees { get; set; } = new();

    public int AttendeeCount => Attendees.Count;
    public bool IsFull => AttendeeCount >= Capacity;
    public double FillPercentage => Capacity > 0 ? (double)AttendeeCount / Capacity * 100 : 0;
}

public class AttendeeRecord
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CheckedInAt { get; set; }
    public bool IsCheckedIn { get; set; } = false;
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Registered;
}

public enum AttendanceStatus
{
    Registered,
    CheckedIn,
    Cancelled,
    NoShow
}
