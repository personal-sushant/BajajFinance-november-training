using amazon.domain.ViewModels;

namespace amazon.application.Contracts;


public interface ICommonQueriesRepository
{




    Task<List<YourCartVM>> GetAllCartItemsAsync(int cartId);
}
