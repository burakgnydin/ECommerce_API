using ECommerce_API.Entities;

namespace ECommerce_API.Service.Abstract
{
    public interface IBasketService
    {
        Task<ServiceResponse<Basket>> AddBasket(Basket basket);
        Task<ServiceResponse<Basket>> DeleteBasket(Basket basket);

    }
}
