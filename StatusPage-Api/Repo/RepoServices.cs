namespace statuspage.Domain;
using statuspage.Dto;
using statuspage.Models;
public class Service
{
    public List<ServiceM> services {get; set;} = new();
    private int ServiceId = 0;
    public void Add(rqService rq)
    {
        services.Add(new ServiceM
        {
            Id = ++ServiceId,
            Name = rq.Name,
            Description = rq.Description,
            State = ServiceM.E_State.Added
        });
    }
    public ServiceM? IdentifyServicebyId(int Id) => services.FirstOrDefault(s => s.Id == Id);
}
