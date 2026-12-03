using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class EventRegistrationService
{
    private readonly ICommonRepository<EventRegistration> _registrationRepository;

    public EventRegistrationService(ICommonRepository<EventRegistration> registrationRepository)
    {
        _registrationRepository = registrationRepository;
    }

    public Task<List<EventRegistration>> GetAllAsync() => _registrationRepository.GetAllAsync();

    public Task<EventRegistration?> GetByIdAsync(int id) => _registrationRepository.GetByIdAsync(id);

    public async Task<EventRegistration> AddAsync(EventRegistration registration)
    {
        registration.Id = 0;
        registration.Event = null;
        registration.Employee = null;
        registration.RegisteredAt = registration.RegisteredAt == default
            ? DateTime.UtcNow
            : registration.RegisteredAt;

        await _registrationRepository.AddAsync(registration);
        return registration;
    }

    public async Task<EventRegistration?> UpdateAsync(int id, EventRegistration registrationRequest)
    {
        var registration = await _registrationRepository.GetByIdAsync(id);
        if (registration is null)
        {
            return null;
        }

        registration.EventId = registrationRequest.EventId;
        registration.EmployeeId = registrationRequest.EmployeeId;
        registration.Status = registrationRequest.Status;
        registration.CheckInTime = registrationRequest.CheckInTime;
        registration.QrCodeToken = registrationRequest.QrCodeToken;

        await _registrationRepository.UpdateAsync(registration);
        return registration;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _registrationRepository.DeleteAsync(id) > 0;
    }
}
