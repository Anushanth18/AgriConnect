namespace AdminApi.Entities
{
    public class UserAccount
    {
        public int UserAccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }
} 