using statuspage.Dto;
using statuspage.Models;

namespace statuspage.Domain;
public class Reports
{
    public List<ReportModel> reports = new();
    public void Add(rqReport rq)
    {
        reports.Add(new ReportModel
        {
           ServiceId = rq.ServiceId,
           Description = rq.Description,
           CreatedAt = DateTime.Now,
           ReportBy = "Admin" //will have mechanism in the feature
        });
    }
}