using System;
using System.Text.Json;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Data
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IUnitOfWork unitOfWork;
        public BasketRepository(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> DeleteBasketAsync(int basketId)
        {
            CustomerBasket basket = await GetBasketAsync(basketId);
            
            unitOfWork.Repository<CustomerBasket>().Delete(basket);

            return unitOfWork.Complete().IsCompletedSuccessfully;
        }

        public async Task<CustomerBasket> GetBasketAsync(int basketId)
        {
            var data = await unitOfWork.Repository<CustomerBasket>().GetByIdAsync(basketId);
            return data;
        }

        public async Task<CustomerBasket> PersistBasketAsync(CustomerBasket basket)
        {
            var data = await GetBasketAsync(basket.Id);
            
            if (data != null)
            {
                data.ShippingPrice = basket.ShippingPrice;
                data.PaymentIntentId = basket.PaymentIntentId;
                data.ClientSecret = basket.ClientSecret;
                data.DeliveryMethodId = basket.DeliveryMethodId;

                unitOfWork.Repository<CustomerBasket>().Update(data);


            }
            else
            {
                unitOfWork.Repository<CustomerBasket>().Add(basket);
            }
            await unitOfWork.Complete();

            return basket;
        }
    }
}