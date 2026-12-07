using AdminApi.Entities;

namespace AdminApi.IServices
{
    public interface IActivityService
    {
        List<Activity> GetRecentActivities();

        void AddActivity(string description, string action);
    }
}
