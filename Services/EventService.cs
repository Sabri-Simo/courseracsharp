using System;
using System.Collections.Generic;
using System.Linq;

namespace EventEaseApp.Services
{
    public class EventService
    {
        private List<EventModel> _events;
        private Dictionary<int, List<Registration>> _registrations;
        private int _nextEventId;

        public EventService()
        {
            _nextEventId = 1;
            _events = new List<EventModel>();
            _registrations = new Dictionary<int, List<Registration>>();
            
            // Generate large test dataset for performance testing
            GenerateTestData(100); // Generate 100 events
        }

        private void GenerateTestData(int count)
        {
            var locations = new[] { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego", "Dallas", "San Jose", "Austin", "Jacksonville", "Fort Worth", "Columbus", "Charlotte" };
            var eventTypes = new[] { "Conference", "Workshop", "Seminar", "Festival", "Expo", "Meetup", "Hackathon", "Webinar", "Summit", "Symposium" };
            var topics = new[] { "Tech", "Business", "Art", "Music", "Science", "Health", "Education", "Sports", "Gaming", "Design" };
            
            var random = new Random(42); // Fixed seed for reproducibility
            var startDate = new DateTime(2025, 11, 5);

            for (int i = 0; i < count; i++)
            {
                var topic = topics[random.Next(topics.Length)];
                var eventType = eventTypes[random.Next(eventTypes.Length)];
                var location = locations[random.Next(locations.Length)];
                var date = startDate.AddDays(random.Next(1, 365));
                
                _events.Add(new EventModel
                {
                    EventId = _nextEventId++,
                    Name = $"{topic} {eventType}",
                    Date = date,
                    Location = location,
                    Description = $"Join us for an exciting {topic.ToLower()} {eventType.ToLower()} in {location}. This event will feature expert speakers and networking opportunities.",
                    OrganizerName = $"Organizer {i + 1}",
                    OrganizerEmail = $"organizer{i + 1}@example.com",
                    Capacity = random.Next(50, 500)
                });
                _registrations[_nextEventId - 1] = new List<Registration>();
            }
        }

        public List<EventModel> GetAllEvents()
        {
            return _events.OrderBy(e => e.Date).ThenBy(e => e.EventId).ToList();
        }

        public EventModel? GetEventById(int id)
        {
            return _events.FirstOrDefault(e => e.EventId == id);
        }

        public void AddEvent(EventModel newEvent)
        {
            newEvent.EventId = _nextEventId++;
            _events.Add(newEvent);
            _registrations[newEvent.EventId] = new List<Registration>();
        }

        public bool RegisterForEvent(int eventId, string userName, string userEmail)
        {
            if (!_registrations.ContainsKey(eventId))
            {
                _registrations[eventId] = new List<Registration>();
            }

            // Check if user is already registered
            if (IsUserRegistered(eventId, userEmail))
            {
                return false;
            }

            var eventModel = GetEventById(eventId);
            if (eventModel != null && _registrations[eventId].Count >= eventModel.Capacity)
            {
                return false; // Event is full
            }

            _registrations[eventId].Add(new Registration
            {
                UserName = userName,
                UserEmail = userEmail,
                RegistrationDate = DateTime.Now
            });

            return true;
        }

        public bool IsUserRegistered(int eventId, string userEmail)
        {
            if (!_registrations.ContainsKey(eventId))
            {
                return false;
            }

            return _registrations[eventId].Any(r => r.UserEmail?.Equals(userEmail, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        public int GetRegistrationCount(int eventId)
        {
            if (!_registrations.ContainsKey(eventId))
            {
                return 0;
            }

            return _registrations[eventId].Count;
        }

        public List<Registration> GetEventRegistrations(int eventId)
        {
            if (!_registrations.ContainsKey(eventId))
            {
                return new List<Registration>();
            }

            return _registrations[eventId];
        }

        public List<EventModel> GetEventsHostedByUser(string userEmail)
        {
            if (string.IsNullOrEmpty(userEmail))
            {
                return new List<EventModel>();
            }

            return _events
                .Where(e => e.OrganizerEmail?.Equals(userEmail, StringComparison.OrdinalIgnoreCase) ?? false)
                .OrderBy(e => e.Date)
                .ThenBy(e => e.EventId)
                .ToList();
        }

        public List<EventModel> GetEventsRegisteredByUser(string userEmail)
        {
            if (string.IsNullOrEmpty(userEmail))
            {
                return new List<EventModel>();
            }

            var registeredEventIds = _registrations
                .Where(kvp => kvp.Value.Any(r => r.UserEmail?.Equals(userEmail, StringComparison.OrdinalIgnoreCase) ?? false))
                .Select(kvp => kvp.Key)
                .ToList();

            return _events
                .Where(e => registeredEventIds.Contains(e.EventId))
                .OrderBy(e => e.Date)
                .ThenBy(e => e.EventId)
                .ToList();
        }
    }

    public class EventModel
    {
        public int EventId { get; set; }
        public string? Name { get; set; }
        public DateTime Date { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? OrganizerName { get; set; }
        public string? OrganizerEmail { get; set; }
        public int Capacity { get; set; }
    }

    public class Registration
    {
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
