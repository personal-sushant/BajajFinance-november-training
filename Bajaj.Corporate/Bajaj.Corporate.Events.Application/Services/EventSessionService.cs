using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class EventSessionService
{
    private readonly ICommonRepository<EventSession> _sessionRepository;

    public EventSessionService(ICommonRepository<EventSession> sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public Task<List<EventSession>> GetAllAsync() => _sessionRepository.GetAllAsync();

    public Task<EventSession?> GetByIdAsync(int id) => _sessionRepository.GetByIdAsync(id);

    public async Task<EventSession> AddAsync(EventSession session)
    {
        session.Id = 0;
        session.Event = null;

        await _sessionRepository.AddAsync(session);
        return session;
    }

    public async Task<EventSession?> UpdateAsync(int id, EventSession sessionRequest)
    {
        var session = await _sessionRepository.GetByIdAsync(id);
        if (session is null)
        {
            return null;
        }

        session.EventId = sessionRequest.EventId;
        session.Title = sessionRequest.Title;
        session.Description = sessionRequest.Description;
        session.SpeakerName = sessionRequest.SpeakerName;
        session.StartTime = sessionRequest.StartTime;
        session.EndTime = sessionRequest.EndTime;
        session.RoomOrTrack = sessionRequest.RoomOrTrack;

        await _sessionRepository.UpdateAsync(session);
        return session;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _sessionRepository.DeleteAsync(id) > 0;
    }
}
