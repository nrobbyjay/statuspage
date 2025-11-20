using statuspage.Models;
using statuspage.Dto;
using statuspage.Validators;
using statuspage.Mapper;
using statuspage.Domain;

using FluentValidation;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddSingleton<Service>();
builder.Services.AddSingleton<Events>();
builder.Services.AddSingleton<Reports>();

var app = builder.Build();

app.MapGet("/status", () =>
{
    //return calculated uptime foreach service
});

app.MapGet("/services", (Service svc) => Results.Ok(svc.services.Select(s => s.ToResponse())));
app.MapGet("/events", (Events _events) => Results.Ok(_events.events.Select(e => e.ToResponse())));
app.MapGet("/reports", (Reports _report) => Results.Ok(_report.reports.Select(e => e.ToResponse())));


app.MapPost("/service/add", async (rqService rq, IValidator<rqService> validator, Service service) =>
{
    var result = await validator.ValidateAsync(rq);
    if (!result.IsValid) return Results.BadRequest(result.Errors);
    service.Add(rq);
    return Results.Ok("Service Added!");
});

app.MapPost("/report/add", async (rqReport rq, IValidator<rqReport> validator, Reports _report) =>
{
    var result = await validator.ValidateAsync(rq);
    if(!result.IsValid) return Results.BadRequest(result.Errors);
    _report.Add(rq);
    return Results.Ok("Report Added!");
});

app.MapPost("/event/add", async (rqEvent rq, IValidator<rqEvent> validator, Service _service, Events events) =>
{
    var result = await validator.ValidateAsync(rq);
    if (!result.IsValid) return Results.BadRequest(result.Errors);
    if (_service.IdentifyServicebyId(rq.Id) == null)
    {
        return Results.BadRequest("Service not found!");
    }
    events.Add(_service.IdentifyServicebyId(rq.Id), rq);
    return Results.Ok("Event Added!");
});



app.Run();