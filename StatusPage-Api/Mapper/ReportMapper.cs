namespace statuspage.Mapper;

using statuspage.Models;
using statuspage.Dto;

public static class ReportMapper
{
    public static rsReport ToResponse(this ReportModel m)=> new rsReport(
        m.ServiceId,
        m.Description
    );
}