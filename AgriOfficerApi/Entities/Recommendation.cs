namespace AgriOfficerApi.Entities;

public class Recommendation
{
    public int Id { get; set; }

    public int FarmerId { get; set; }

    public string CropName { get; set; } = "";

    public string Category { get; set; } = "";

    public string Message { get; set; } = "";

    public string OfficerName { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}