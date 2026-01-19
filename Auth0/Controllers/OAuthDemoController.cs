using System.Security.Claims;
using Auth0.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth0.Controllers;

public class OAuthDemoController : Controller
{
    private string FilePath => Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "oauthdata.json");

    [Authorize]
    [HttpGet("/oauth-demo")]
    public async Task<IActionResult> Index()
    {
        var data = await BuildOAuthDataFromCurrentUserAsync();

        var json = OAuthData.SerializeToJson(data);
        var output = BuildGrid(data);

        ViewBag.Json = json;
        ViewBag.FilePath = FilePath;
        ViewBag.Message = " Data loaded from the logged-in user.";

        return View(output);
    }

    //Deserialize and then re-serialize 
    [Authorize]
    [HttpPost("/oauth-demo/serialize")]
    public IActionResult SerializeRoundtrip([FromForm] string jsonInput)
    {
        var obj = OAuthData.DeserializeFromJson(jsonInput);
        var jsonOut = OAuthData.SerializeToJson(obj);

        ViewBag.Json = jsonOut;
        ViewBag.FilePath = FilePath;
        ViewBag.Message = "OK: Deserializado -> Objeto -> Serializado (roundtrip).";

        return View("Index", BuildGrid(obj));
    }

    // save File
    [Authorize]
    [HttpPost("/oauth-demo/save")]
    public async Task<IActionResult> Save([FromForm] string jsonInput)
    {
        await OAuthData.SaveJsonToFileAsync(FilePath, jsonInput);

        var obj = OAuthData.DeserializeFromJson(jsonInput);
        ViewBag.Json = jsonInput;
        ViewBag.FilePath = FilePath;
        ViewBag.Message = "OK: JSON guardado en archivo.";

        return View("Index", BuildGrid(obj));
    }

    // Read from the file
    [Authorize]
    [HttpPost("/oauth-demo/load")]
    public async Task<IActionResult> Load()
    {
        var json = await OAuthData.LoadJsonFromFileAsync(FilePath);
        var obj = OAuthData.DeserializeFromJson(json);

        ViewBag.Json = json;
        ViewBag.FilePath = FilePath;
        ViewBag.Message = "OK: JSON leído desde archivo.";

        return View("Index", BuildGrid(obj));
    }

 

    private async Task<OAuthData> BuildOAuthDataFromCurrentUserAsync()
    {
        
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
        var nameIdentifier = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value
                             ?? User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;


        var accessToken = await HttpContext.GetTokenAsync("access_token");
        var idToken = await HttpContext.GetTokenAsync("id_token");
        var refreshToken = await HttpContext.GetTokenAsync("refresh_token");

        
        var tokenType = await HttpContext.GetTokenAsync("token_type") ?? "Bearer";

        
        DateTimeOffset? expiresAt = null;

        var expiresAtRaw = await HttpContext.GetTokenAsync("expires_at");
        if (DateTimeOffset.TryParse(expiresAtRaw, out var parsed))
            expiresAt = parsed;

        
        var issuedAt = DateTimeOffset.UtcNow;
        int? expiresIn = null;

        if (expiresAt.HasValue)
        {
            var diff = expiresAt.Value - issuedAt;
            if (diff.TotalSeconds > 0)
                expiresIn = (int)diff.TotalSeconds;
        }

        return new OAuthData
        {
            Protocol = "GridLock",
            UserEmail = email,
            NameIdentifier = nameIdentifier,

            Token = accessToken,
            RefreshToken = refreshToken,
            TokenId = idToken,
            TokenType = tokenType,

            IssuedAt = issuedAt,
            ExpiresAt = expiresAt,
            ExpiresIn = expiresIn
        };
    }

    private static OAuthGridOutput BuildGrid(OAuthData data)
    {
        var output = new OAuthGridOutput { Protocol = data.Protocol };

        void Add(string col, string? value, bool mask = false)
        {
            output.Rows.Add(new OAuthGridRow
            {
                Column = col,
                Value = value,
                Encrypted = mask ? Mask(value) : ""
            });
        }

        Add("Protocol", data.Protocol);
        Add("UserEmail", data.UserEmail);
        Add("NameIdentifier", data.NameIdentifier, mask: true);

        Add("Token (Access Token)", data.Token, mask: true);
        Add("RefreshToken", data.RefreshToken, mask: true);
        Add("TokenId (ID Token)", data.TokenId, mask: true);
        Add("TokenType", data.TokenType);

        Add("ExpiresIn", data.ExpiresIn?.ToString());
        Add("IssuedAt", data.IssuedAt?.ToString("u"));
        Add("ExpiresAt", data.ExpiresAt?.ToString("u"));

        return output;
    }

    private static string Mask(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        if (value.Length <= 10) return new string('*', value.Length);
        return $"{value[..6]}...{value[^4..]}";
    }
}
