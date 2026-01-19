namespace Auth0.DTOs;

public class AuthDto
{

    public string Protocol { get; set; } = "GridLock";


    public string? UserEmail { get; set; }

    // Tokens
    public string? Token { get; set; }        
    public string? RefreshToken { get; set; }  
    public string? TokenId { get; set; }       
    public string? TokenType { get; set; }    

   
    public int? ExpiresIn { get; set; }        
    public DateTimeOffset? IssuedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    public string? NameIdentifier { get; set; }
}
