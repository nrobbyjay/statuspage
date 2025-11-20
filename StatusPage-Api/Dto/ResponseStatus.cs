namespace statuspage.Dto;

using statuspage.Models;
public record rsStatus(DateTime date, int totalUptime, List<ServiceM> ServiceStatus);