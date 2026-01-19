using System.Text;
using System.Text.Json;

namespace Auth0.DTOs;

public class OAuthData
{
   
    public string Protocol { get; set; } = "GridLock";
    public string? UserEmail { get; set; }

    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
    public string? TokenId { get; set; }
    public string? TokenType { get; set; }

    public int? ExpiresIn { get; set; }
    public DateTimeOffset? IssuedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }

    public string? NameIdentifier { get; set; }

 
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };


    //Serialize object -> JSON string
    public static string SerializeToJson(OAuthData data)
        => JsonSerializer.Serialize(data, _jsonOptions);

    //Deserialize JSON string -> object
    public static OAuthData DeserializeFromJson(string json)
        => JsonSerializer.Deserialize<OAuthData>(json, _jsonOptions)
           ?? throw new InvalidOperationException("No se pudo deserializar el JSON a OAuthData.");

    public static Stream JsonToStream(string json)
        => new MemoryStream(Encoding.UTF8.GetBytes(json));

  
    public static async Task<string> StreamToJsonAsync(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        stream.Position = 0;
        return await reader.ReadToEndAsync();
    }

    // Save Json
    public static async Task SaveJsonToFileAsync(string filePath, string json)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
    }

    // Read JSON from file
    public static async Task<string> LoadJsonFromFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("The file does not exist.", filePath);

        return await File.ReadAllTextAsync(filePath, Encoding.UTF8);
    }

    public static Task SaveObjectToFileAsync(string filePath, OAuthData data)
        => SaveJsonToFileAsync(filePath, SerializeToJson(data));

    public static async Task<OAuthData> LoadObjectFromFileAsync(string filePath)
        => DeserializeFromJson(await LoadJsonFromFileAsync(filePath));
}
