using AdminApi.Data;
using AdminApi.Entities;
using AdminApi.IServices;

namespace AdminApi.Services
{
    public class ActivityService : IActivityService
    {
        private readonly AdminDbContext _context;

        public ActivityService(AdminDbContext context)
        {
            _context = context;
        }

        public List<Activity> GetRecentActivities()
        {
            return _context.Activities
                .OrderByDescending(a => a.ActivityId)
                .Take(10)
                .ToList();
        }

        public void AddActivity(string description, string action)
        {
            var activity = new Activity
            {
                Description = description,
                Action = action
            };

            _context.Activities.Add(activity);
            _context.SaveChanges();
        }
    }
}