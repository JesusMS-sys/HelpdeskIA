namespace HelpDeskIA.Web.Dtos.Auth;

public sealed record LoginResponseDto(string Token, DateTime ExpiresAtUtc);
