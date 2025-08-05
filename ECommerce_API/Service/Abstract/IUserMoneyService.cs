using ECommerce_API.Entities;

namespace ECommerce_API.Service.Abstract
{
    public interface IUserMoneyService
    {
        Task<ServiceResponse<UserMoney>> AddMoney(UserMoney userMoney);
        Task<ServiceResponse<UserMoney>> DeleteMoney(decimal price);
    }
}
