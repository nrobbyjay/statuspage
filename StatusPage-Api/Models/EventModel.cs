namespace statuspage.Models;
public class EventsM
{
    public required ServiceM RelatedService {get; set;}
    public int Id {get; set;}
    public string? Log {get; set;}
    public DateTime AddedAt {get; set;}
    public int State {get; set;}
}