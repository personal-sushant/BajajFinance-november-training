using amazon.application.Contracts;
using amazon.domain.ViewModels;

namespace amazon.application.Services;

public class CommonQueriesService(ICommonQueriesRepository _commonQueriesRepository)
{
    public async Task<List<YourCartVM>> GetYourCartItemsAsync(int cartId)
    {
        return await _commonQueriesRepository.GetAllCartItemsAsync(cartId);
    }
}