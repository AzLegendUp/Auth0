namespace Auth0.DTOs;

public class OAuthGridOutput
{
    public string Protocol { get; set; } = "GridLock";
    public List<OAuthGridRow> Rows { get; set; } = new();
}

public class OAuthGridRow
{
    public string Column { get; set; } = "";
    public string? Value { get; set; }
    public string? Encrypted { get; set; } // “mask demo”
}
