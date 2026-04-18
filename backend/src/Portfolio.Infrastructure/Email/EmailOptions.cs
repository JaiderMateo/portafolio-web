namespace Portfolio.Infrastructure.Email;

public class EmailOptions
{
    public const string SectionName = "Email";
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; } = 587;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string FromName { get; set; } = "Portfolio";
    public string ToEmail { get; set; } = "";
}
