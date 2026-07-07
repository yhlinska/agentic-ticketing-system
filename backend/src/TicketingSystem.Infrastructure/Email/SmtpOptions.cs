namespace TicketingSystem.Infrastructure.Email;

public class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 1025;
    public string? User { get; set; }
    public string? Password { get; set; }
    public bool UseSsl { get; set; }
    public string FromAddress { get; set; } = "no-reply@ticketing.local";
    public string FromName { get; set; } = "Ticketing System";
}
