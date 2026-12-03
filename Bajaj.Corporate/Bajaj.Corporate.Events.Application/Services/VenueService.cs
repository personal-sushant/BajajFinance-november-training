using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class VenueService
{
    private readonly ICommonRepository<Venue> _venueRepository;

    public VenueService(ICommonRepository<Venue> venueRepository)
    {
        _venueRepository = venueRepository;
    }

    public Task<List<Venue>> GetAllAsync() => _venueRepository.GetAllAsync();

    public Task<Venue?> GetByIdAsync(int id) => _venueRepository.GetByIdAsync(id);

    public async Task<Venue> AddAsync(Venue venue)
    {
        venue.Id = 0;
        venue.Organization = null;
        venue.Events = null;

        await _venueRepository.AddAsync(venue);
        return venue;
    }

    public async Task<Venue?> UpdateAsync(int id, Venue venueRequest)
    {
        var venue = await _venueRepository.GetByIdAsync(id);
        if (venue is null)
        {
            return null;
        }

        venue.OrganizationId = venueRequest.OrganizationId;
        venue.Name = venueRequest.Name;
        venue.LocationType = venueRequest.LocationType;
        venue.AddressOrLink = venueRequest.AddressOrLink;
        venue.MaxCapacity = venueRequest.MaxCapacity;

        await _venueRepository.UpdateAsync(venue);
        return venue;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _venueRepository.DeleteAsync(id) > 0;
    }
}
