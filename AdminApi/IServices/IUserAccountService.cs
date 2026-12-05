using AdminApi.DTOs;
using AdminApi.Entities;

namespace AdminApi.IServices
{
    public interface IUserAccountService
    {
        List<UserAccount> GetAllUsers();
        UserAccount? GetUserById(int id);
        UserAccount AddUser(UserAccountDto user);
        bool UpdateUser(int id, UserAccountDto user);
        bool DeleteUser(int id);
    }
}
