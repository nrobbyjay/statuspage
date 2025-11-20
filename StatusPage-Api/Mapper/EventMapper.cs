namespace statuspage.Mapper;

using statuspage.Models;
using statuspage.Dto;

public static class EventMapper
{
    public static rsEvent ToResponse(this EventsM m)=> new rsEvent(
        m.Id,
        m.State,
        m.Log
    );
}