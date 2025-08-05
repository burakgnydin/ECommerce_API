using ECommerce_API.Entities;

namespace ECommerce_API.Service.Abstract
{
    public interface IAuthService
    {
        Task<ServiceResponse<int>> Register(User user, string password);
        Task<bool> UserExist(string email);
        Task<ServiceResponse<string>> Login(string email, string password);
        Task<ServiceResponse<bool>> ChangePassword(string oldPassword, string newPassword, string confirmPassword);
        int GetUserId();
        string GetUserEmail();
        Task<User> GetUserById(string email);
        Task<ServiceResponse<bool>> RoleForAdmin(string email);
        Task<ServiceResponse<bool>> DeleteAcoount(string password);
    }
}
