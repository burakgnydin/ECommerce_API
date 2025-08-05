using ECommerce_API.DataContext;
using ECommerce_API.Entities;
using ECommerce_API.Service.Abstract;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_API.Service.Concrete
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IBasketService _basketService;
        private readonly IAuthService _authService;
        private readonly IUserMoneyService _userMoneyService;
        private readonly IEmailSender _emailSender;
        public OrderService(IAuthService authService, ApplicationDbContext context, IBasketService basketService, IUserMoneyService userMoneyService, IEmailSender emailSender)
        {
            _authService = authService;
            _context = context;
            _basketService = basketService;
            _userMoneyService = userMoneyService;
            _emailSender = emailSender;
        }
        public async Task<ServiceResponse<List<Order>>> GetOrderByUser()
        {
            var user = _authService.GetUserId();
            var result = await _context.Orders.Where(x => x.UserId == user).ToListAsync();
            if (result == null)
            {
                return new ServiceResponse<List<Order>>
                {
                    Success = false,
                    Message = "No orders found for this user."
                };
            }
            else
            {
                return new ServiceResponse<List<Order>>
                {
                    Data = result,
                    Success = true,
                    Message = "Orders retrieved successfully."
                };
            }
        }

        public async Task<ServiceResponse<bool>> Refund(int orderId)
        {
            var user = _authService.GetUserId();
            var anyOrder = await _context.Orders.AnyAsync(x => x.UserId == user);
            var response = await _context.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
            var userMoney = await _context.UserMoneys.FirstOrDefaultAsync(x => x.UserId == user);

            if (anyOrder == true)
            {
                response.Status = false;
                _context.Orders.Update(response);
                await _context.SaveChangesAsync();
            }
            if (response.Status == false)
            {
                userMoney.Money = userMoney.Money + response.TotalPrice;
                _context.UserMoneys.Update(userMoney);
                await _context.SaveChangesAsync();
                return new ServiceResponse<bool>
                {
                    Success = true,
                    Message = "Refund successful."
                };
            }
            return new ServiceResponse<bool>
            {
                Success = false,
            };
        }

        public async Task<ServiceResponse<List<Order>>> StoreCartItem(List<Order> order)
        {
            var user = _authService.GetUserId();
            var result = await _context.Baskets.Where(x => x.UserId == user).ToListAsync();
            var checkMoney = await _context.UserMoneys.FirstOrDefaultAsync(x => x.UserId == user);
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == user);
            var Orders = await _context.Orders.FirstOrDefaultAsync(x => x.UserId == user);

            decimal count = 0;
            if (result == null)
            {
                return new ServiceResponse<List<Order>>
                {
                    Message = "No items in the basket.",
                    Success = false
                };
            }
            foreach (var item in result)
            {
                count = count + item.TotalPrice;
            }
            if (checkMoney.Money<count)
            {
                return new ServiceResponse<List<Order>>
                {
                    Message = "Your money is not equaals this product",
                    Success = false
                };
            }
            foreach (var item in result)
            {
                Order deneme = new Order();
                deneme.ProductName = item.ProductName;
                deneme.UserId = item.UserId;
                deneme.ProductId = item.ProductId;
                deneme.ProductPrice = item.Price;
                deneme.Status = true;
                deneme.TotalPrice = item.TotalPrice;
                order.Add(deneme);
                await _basketService.DeleteBasket(item);
            }
            _context.Orders.AddRange(order);
            await _userMoneyService.DeleteMoney(count);
            await _context.SaveChangesAsync();
            await _emailSender.SendEmailAsync(User.Email,User.Role,$"Order Confirmation : " +
                $"Your order has been placed successfully. Total amount: {count:C}. Thank you for shopping with us!");
            return new ServiceResponse<List<Order>>
            {
                Success = true,
                Message = "Orders stored successfully.",
            };
        }
    }
}
