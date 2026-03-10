using EventManagerApp.Models;

namespace EventManagerApp.Services;

/// <summary>
/// Singleton service that manages the current user session state across all pages.
/// Implements the Observer pattern via events to notify subscribers of state changes.
/// </summary>
public class SessionStateService
{
    private UserSession? _currentUser;

    public UserSession? CurrentUser => _currentUser;
    public bool IsAuthenticated => _currentUser != null;

    // Event fired whenever session state changes — components subscribe to re-render
    public event Action? OnStateChanged;

    public void Login(UserSession user)
    {
        _currentUser = user;
        NotifyStateChanged();
    }

    public void Logout()
    {
        _currentUser = null;
        NotifyStateChanged();
    }

    public void RegisterForEvent(int eventId)
    {
        if (_currentUser != null && !_currentUser.RegisteredEventIds.Contains(eventId))
        {
            _currentUser.RegisteredEventIds.Add(eventId);
            NotifyStateChanged();
        }
    }

    public void UnregisterFromEvent(int eventId)
    {
        if (_currentUser != null)
        {
            _currentUser.RegisteredEventIds.Remove(eventId);
            NotifyStateChanged();
        }
    }

    public bool IsRegisteredForEvent(int eventId)
        => _currentUser?.RegisteredEventIds.Contains(eventId) ?? false;

    private void NotifyStateChanged() => OnStateChanged?.Invoke();
}
