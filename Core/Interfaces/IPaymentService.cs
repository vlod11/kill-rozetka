using System.Threading.Tasks;
using Core.Entities;
using Core.Entities.OrderAggregate;

namespace Core.Interfaces
{
    public interface IPaymentService
    {
         Task<CustomerBasket> CreateOrUpdatePaymentIntent(int basketId);
         Task<Order> UpdatePaymentOrderSucceeded(string paymentIntentId);
         Task<Order> UpdatePaymentOrderFailed(string paymentIntentId);
    }
}