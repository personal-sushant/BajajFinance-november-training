using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class OrganizationService
{
    private readonly ICommonRepository<Organization> _organizationRepository;

    public OrganizationService(ICommonRepository<Organization> organizationRepository)
    {
        _organizationRepository = organizationRepository;
    }

    public Task<List<Organization>> GetAllAsync() => _organizationRepository.GetAllAsync();

    public Task<Organization?> GetByIdAsync(int id) => _organizationRepository.GetByIdAsync(id);

    public async Task<Organization> AddAsync(Organization organization)
    {
        organization.Id = 0;
        organization.CreatedAt = DateTime.UtcNow;
        await _organizationRepository.AddAsync(organization);
        return organization;
    }

    public async Task<Organization?> UpdateAsync(int id, Organization organizationRequest)
    {
        var organization = await _organizationRepository.GetByIdAsync(id);
        if (organization is null)
        {
            return null;
        }

        organization.Name = organizationRequest.Name;
        organization.Domain = organizationRequest.Domain;
        organization.LogoUrl = organizationRequest.LogoUrl;

        await _organizationRepository.UpdateAsync(organization);
        return organization;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _organizationRepository.DeleteAsync(id) > 0;
    }

}
