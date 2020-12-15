using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IBasketRepository
    {
         Task<CustomerBasket> GetBasketAsync(int basketId);
         Task<CustomerBasket> PersistBasketAsync(CustomerBasket basket);
         Task<bool> DeleteBasketAsync(int basketId);
    }
}