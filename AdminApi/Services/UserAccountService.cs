using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;

namespace AdminApi.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly AdminDbContext _context;

        public UserAccountService(AdminDbContext context)
        {
            _context = context;
        }

        public List<UserAccount> GetAllUsers()
        {
            return _context.UserAccounts.ToList();
        }

        public UserAccount? GetUserById(int id)
        {
            return _context.UserAccounts.Find(id);
        }

        public UserAccount AddUser(UserAccountDto user)
        {
            var newUser = new UserAccount
            {
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Status = user.Status
            };

            _context.UserAccounts.Add(newUser);
            _context.SaveChanges();

            return newUser;
        }

        public bool UpdateUser(int id, UserAccountDto user)
        {
            var existingUser = _context.UserAccounts.Find(id);

            if (existingUser == null)
                return false;

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.Status = user.Status;

            _context.SaveChanges();

            return true;
        }

        public bool DeleteUser(int id)
        {
            var user = _context.UserAccounts.Find(id);

            if (user == null)
                return false;

            _context.UserAccounts.Remove(user);
            _context.SaveChanges();

            return true;
        }
    }
}