using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class EventService
{
    private readonly ICommonRepository<Event> _eventRepository;

    public EventService(ICommonRepository<Event> eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public Task<List<Event>> GetAllAsync() => _eventRepository.GetAllAsync();

    public Task<Event?> GetByIdAsync(int id) => _eventRepository.GetByIdAsync(id);

    public async Task<Event> AddAsync(Event eventEntity)
    {
        eventEntity.Id = 0;
        eventEntity.Organization = null;
        eventEntity.Category = null;
        eventEntity.Venue = null;
        eventEntity.Organizer = null;
        eventEntity.Sessions = null;
        eventEntity.Registrations = null;
        eventEntity.Feedbacks = null;

        await _eventRepository.AddAsync(eventEntity);
        return eventEntity;
    }

    public async Task<Event?> UpdateAsync(int id, Event eventRequest)
    {
        var eventEntity = await _eventRepository.GetByIdAsync(id);
        if (eventEntity is null)
        {
            return null;
        }

        eventEntity.OrganizationId = eventRequest.OrganizationId;
        eventEntity.CategoryId = eventRequest.CategoryId;
        eventEntity.VenueId = eventRequest.VenueId;
        eventEntity.OrganizerId = eventRequest.OrganizerId;
        eventEntity.Title = eventRequest.Title;
        eventEntity.Description = eventRequest.Description;
        eventEntity.BannerUrl = eventRequest.BannerUrl;
        eventEntity.StartDateTime = eventRequest.StartDateTime;
        eventEntity.EndDateTime = eventRequest.EndDateTime;
        eventEntity.RegistrationDeadline = eventRequest.RegistrationDeadline;
        eventEntity.MaxAttendees = eventRequest.MaxAttendees;
        eventEntity.Status = eventRequest.Status;
        eventEntity.IsMandatory = eventRequest.IsMandatory;

        await _eventRepository.UpdateAsync(eventEntity);
        return eventEntity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _eventRepository.DeleteAsync(id) > 0;
    }
}
