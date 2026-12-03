using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public sealed class EventCategoryService
{
    private readonly ICommonRepository<EventCategory> _eventCategoryRepository;

    public EventCategoryService(ICommonRepository<EventCategory> eventCategoryRepository)
    {
        _eventCategoryRepository = eventCategoryRepository;
    }

    public Task<List<EventCategory>> GetAllAsync() => _eventCategoryRepository.GetAllAsync();

    public Task<EventCategory?> GetByIdAsync(int id) => _eventCategoryRepository.GetByIdAsync(id);

    public async Task<EventCategory> AddAsync(EventCategory category)
    {
        category.Id = 0;
        category.Organization = null;
        category.Events = null;

        await _eventCategoryRepository.AddAsync(category);
        return category;
    }

    public async Task<EventCategory?> UpdateAsync(int id, EventCategory categoryRequest)
    {
        var category = await _eventCategoryRepository.GetByIdAsync(id);
        if (category is null)
        {
            return null;
        }

        category.OrganizationId = categoryRequest.OrganizationId;
        category.Name = categoryRequest.Name;
        category.Description = categoryRequest.Description;
        category.ColorCode = categoryRequest.ColorCode;
        category.Icon = categoryRequest.Icon;

        await _eventCategoryRepository.UpdateAsync(category);
        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _eventCategoryRepository.DeleteAsync(id) > 0;
    }
}
