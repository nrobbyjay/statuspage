namespace statuspage.Mapper;

using statuspage.Models;
using statuspage.Dto;

public static class ServiceMapper
{
    public static rsService ToResponse(this ServiceM m)=> new rsService(
        m.Name,
        m.Description ?? "",
        m.Id
    );
}