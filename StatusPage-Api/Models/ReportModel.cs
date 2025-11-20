namespace statuspage.Models;

public class ReportModel
{
    public int ServiceId;
    public required string ReportBy;
    public required string Description;
    public DateTime CreatedAt;
}