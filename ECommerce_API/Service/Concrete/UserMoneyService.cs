using ECommerce_API.DataContext;
using ECommerce_API.Entities;
using ECommerce_API.Service.Abstract;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_API.Service.Concrete
{
    public class UserMoneyService : IUserMoneyService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _authService;
        public UserMoneyService(IAuthService authService, ApplicationDbContext context)
        {
            _authService = authService;
            _context = context;
        }
        public async Task<ServiceResponse<UserMoney>> AddMoney(UserMoney userMoney)
        {
            var user = _authService.GetUserId();
            var result = await _context.UserMoneys.FirstOrDefaultAsync(x => x.UserId == userMoney.UserId);

            if (result != null)
            {
                result.Money += userMoney.Money;
                _context.UserMoneys.Update(result);
                await _context.SaveChangesAsync();
                return new ServiceResponse<UserMoney>
                {
                    Message = $"Your chip money is = {userMoney.Money}",
                    Success = true
                };
            }
            else
            {
                _context.UserMoneys.Add(userMoney);
                await _context.SaveChangesAsync();
                return new ServiceResponse<UserMoney>
                {
                    Data = userMoney,
                    Success = true,
                    Message = $"Your chip money is = {userMoney.Money}"
                };
            }
        }

        public async Task<ServiceResponse<UserMoney>> DeleteMoney(decimal price)
        {
            var user = _authService.GetUserId();
            var response = await _context.UserMoneys.FirstOrDefaultAsync(x => x.UserId == user);
            if (response != null)
            {
                response.Money = response.Money - price;
                _context.UserMoneys.Update(response);
                await _context.SaveChangesAsync();
                return new ServiceResponse<UserMoney>
                {
                    Success = true,
                    Data = response
                };
            }
            else
            {
                return new ServiceResponse<UserMoney>
                {
                    Success = false,
                    Message = "User money not found"
                };
            }
        }
    }
}
