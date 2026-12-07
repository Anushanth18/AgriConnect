
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;

namespace AdminApi.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly AdminDbContext _context;
        private readonly IActivityService _activityService;

        public UserAccountService(
            AdminDbContext context,
            IActivityService activityService)
        {
            _context = context;
            _activityService = activityService;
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

            _activityService.AddActivity(
                "New user registered: " + newUser.Name,
                "Create");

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

            _activityService.AddActivity(
                "User updated: " + existingUser.Name,
                "Update");

            return true;
        }

        public bool DeleteUser(int id)
        {
            var user = _context.UserAccounts.Find(id);

            if (user == null)
                return false;

            string userName = user.Name;

            _context.UserAccounts.Remove(user);
            _context.SaveChanges();

            _activityService.AddActivity(
                "User deleted: " + userName,
                "Delete");

            return true;
        }
    }
}
