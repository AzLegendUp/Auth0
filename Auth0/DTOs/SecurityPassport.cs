namespace Auth0.DTOs
{
    public class SecurityPassport
    {
        public string? UserEmail { get; set; }
        public string? TokenId { get; set; }      
        public string? Token { get; set; }        

        public DateTime ExpiresAtUtc { get; set; }

        public bool IsExpired()
        {
            return DateTime.UtcNow >= ExpiresAtUtc;
        }
    }
}
