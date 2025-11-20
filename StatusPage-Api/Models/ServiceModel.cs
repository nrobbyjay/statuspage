namespace statuspage.Models;

public class ServiceM
{
    public int Id;
    public enum E_State{Up, Down, Degraded, Maintenance, Added}
    public required string Name {get;set;}
    public string? Description {get; set;}
    public E_State State {get; set;}
    public DateTime DateAdded {get; set;}
}