
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services
{
    public class UserAccountService : IUserAccountService
    {
        private readonly AdminDbContext _context;
        private readonly IActivityService _activityService;

        public UserAccountService(AdminDbContext context, IActivityService activityService)
        {
            _context = context;
            _activityService = activityService;
        }

        public List<UserAccount> GetAllUsers()
        {
            SyncAllRegisteredAccounts();
            return _context.UserAccounts
                .OrderByDescending(u => u.UserAccountId)
                .ToList();
        }

        private void SyncAllRegisteredAccounts()
        {
            try
            {
                _context.Database.OpenConnection();
                using var command = _context.Database.GetDbConnection().CreateCommand();
                command.CommandText = @"
INSERT INTO dbo.UserAccounts (Name, Email, Role, Status)
SELECT source.Name, source.Email, source.Role, 'Active'
FROM (
    SELECT FullName AS Name, Email, 'Farmer' AS Role
    FROM AgriFarmerDB.dbo.Farmers

    UNION ALL

    SELECT BusinessName AS Name, Email, 'Agri Supplier' AS Role
    FROM AgriSupplierDB.dbo.Suppliers

    UNION ALL

    SELECT Email AS Name, Email, 'Agri Officer' AS Role
    FROM AgriOfficerDB.dbo.OfficerAccounts

    UNION ALL

    SELECT Name, Email, 'Administrator' AS Role
    FROM AgriAdminDB.dbo.Admins
) AS source
WHERE NULLIF(LTRIM(RTRIM(source.Email)), '') IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.UserAccounts existing
      WHERE LOWER(existing.Email) = LOWER(source.Email)
        AND LOWER(existing.Role) = LOWER(source.Role)
  );";
                command.ExecuteNonQuery();
            }
            finally
            {
                _context.Database.CloseConnection();
            }
        }

        public UserAccount? GetUserById(int id)
        {
            SyncAllRegisteredAccounts();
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

            _activityService.AddActivity("New user registered: " + newUser.Name, "Create");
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

            _activityService.AddActivity("User updated: " + existingUser.Name, "Update");
            return true;
        }

        public bool DeleteUser(int id)
        {
            var user = _context.UserAccounts.Find(id);

            if (user == null)
                return false;

            var userName = user.Name;
            _context.UserAccounts.Remove(user);
            _context.SaveChanges();

            _activityService.AddActivity("User deleted: " + userName, "Delete");
            return true;
        }
    }
}
