namespace TicketingSystem.Application.Common;

public class AppOptions
{
    public const string SectionName = "App";

    public string FrontendBaseUrl { get; set; } = string.Empty;
    public int EmailVerificationTokenExpiryHours { get; set; } = 24;
    public string[] CorsOrigins { get; set; } = [];
}
