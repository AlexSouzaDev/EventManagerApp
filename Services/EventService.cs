using EventManagerApp.Models;

namespace EventManagerApp.Services;

/// <summary>
/// Singleton service managing all event data with in-memory storage.
/// In a production app this would call a REST API.
/// </summary>
public class EventService
{
    private readonly List<EventModel> _events;

    public event Action? OnEventsChanged;

    public EventService()
    {
        // Seed with realistic sample data
        _events = new List<EventModel>
        {
            new EventModel
            {
                Id = 1,
                Name = "Global Tech Summit 2025",
                Description = "The premier technology conference bringing together innovators, engineers, and entrepreneurs from around the world to explore emerging trends in AI, cloud computing, and cybersecurity.",
                Date = DateTime.Today.AddDays(14),
                Location = "San Francisco Convention Center",
                Capacity = 500,
                Category = "Conference",
                Tags = new List<string> { "AI", "Cloud", "Security" },
                IsPublished = true
            },
            new EventModel
            {
                Id = 2,
                Name = "Blazor & .NET Workshop",
                Description = "A hands-on full-day workshop covering modern Blazor WebAssembly development patterns, component architecture, and state management strategies.",
                Date = DateTime.Today.AddDays(7),
                Location = "Microsoft Campus, Building 99",
                Capacity = 50,
                Category = "Workshop",
                Tags = new List<string> { "Blazor", ".NET", "C#" },
                IsPublished = true
            },
            new EventModel
            {
                Id = 3,
                Name = "UX Design Masterclass",
                Description = "Learn industry best practices for designing accessible, user-centered interfaces. Featuring live design critiques, portfolio reviews, and networking with senior UX professionals.",
                Date = DateTime.Today.AddDays(21),
                Location = "Design Hub, New York",
                Capacity = 75,
                Category = "Masterclass",
                Tags = new List<string> { "UX", "Design", "Accessibility" },
                IsPublished = true
            },
            new EventModel
            {
                Id = 4,
                Name = "Startup Pitch Night",
                Description = "Eight early-stage startups pitch to a panel of investors. Audience voting determines the People's Choice Award. Networking reception to follow.",
                Date = DateTime.Today.AddDays(5),
                Location = "Innovation Loft, Austin",
                Capacity = 150,
                Category = "Networking",
                Tags = new List<string> { "Startup", "VC", "Pitch" },
                IsPublished = true
            }
        };

        // Add some fake attendees to event 1
        _events[0].Attendees.Add(new AttendeeRecord { UserId = "demo-1", Name = "Alice Johnson", Email = "alice@example.com", Status = AttendanceStatus.CheckedIn, IsCheckedIn = true, CheckedInAt = DateTime.Now.AddHours(-1) });
        _events[0].Attendees.Add(new AttendeeRecord { UserId = "demo-2", Name = "Bob Martinez", Email = "bob@example.com", Status = AttendanceStatus.Registered });
        _events[1].Attendees.Add(new AttendeeRecord { UserId = "demo-3", Name = "Carol White", Email = "carol@example.com", Status = AttendanceStatus.Registered });
    }

    public IReadOnlyList<EventModel> GetAll() => _events.AsReadOnly();

    public EventModel? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public void Add(EventModel ev)
    {
        ev.Id = _events.Any() ? _events.Max(e => e.Id) + 1 : 1;
        _events.Add(ev);
        OnEventsChanged?.Invoke();
    }

    public void Update(EventModel updated)
    {
        var index = _events.FindIndex(e => e.Id == updated.Id);
        if (index >= 0)
        {
            _events[index] = updated;
            OnEventsChanged?.Invoke();
        }
    }

    public void Delete(int id)
    {
        var ev = _events.FirstOrDefault(e => e.Id == id);
        if (ev != null)
        {
            _events.Remove(ev);
            OnEventsChanged?.Invoke();
        }
    }

    public bool RegisterAttendee(int eventId, AttendeeRecord attendee)
    {
        var ev = GetById(eventId);
        if (ev == null || ev.IsFull) return false;
        if (ev.Attendees.Any(a => a.UserId == attendee.UserId)) return false;
        ev.Attendees.Add(attendee);
        OnEventsChanged?.Invoke();
        return true;
    }

    public bool CheckIn(int eventId, string userId)
    {
        var ev = GetById(eventId);
        var attendee = ev?.Attendees.FirstOrDefault(a => a.UserId == userId);
        if (attendee == null) return false;
        attendee.IsCheckedIn = true;
        attendee.Status = AttendanceStatus.CheckedIn;
        attendee.CheckedInAt = DateTime.Now;
        OnEventsChanged?.Invoke();
        return true;
    }
}
