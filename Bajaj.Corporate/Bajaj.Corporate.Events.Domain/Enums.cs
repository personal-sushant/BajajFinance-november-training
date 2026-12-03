namespace Bajaj.Corporate.Events.Domain;

public enum LocationType
{
    Physical = 1,
    Virtual = 2,
    Hybrid = 3
}

public enum EventStatus
{
    Draft = 1,
    Published = 2,
    Ongoing = 3,
    Completed = 4,
    Cancelled = 5
}

public enum RegistrationStatus
{
    Registered = 1,
    Waitlisted = 2,
    Cancelled = 3,
    Attended = 4,
    NoShow = 5
}
