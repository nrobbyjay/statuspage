using statuspage.Dto;
using statuspage.Models;

namespace statuspage.Domain;

public class Events
{
    public List<EventsM> events {get; set;} = new();
    public void Add(ServiceM service, rqEvent rq)
    {
        events.Add(new EventsM
        {
            RelatedService = service,
            Log = rq.Log,
            State = rq.State,
            AddedAt = DateTime.Now
        });
    }
}