namespace AdminApi.Entities
{
    public class Activity
    {
        public int ActivityId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
