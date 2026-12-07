namespace EEMS.Expense.Infrastructure.Auth;

public class JwtParameters
{
    public string SecretKey { get; set; } = "your_secret_key_here";
    public string Issuer { get; set; } = "your_issuer";
    public string Audience { get; set; } = "your_audience";
    public int ExpirationMinutes { get; set; } = 60;
}