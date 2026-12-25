namespace Client.Services;

/// <summary>The signed-in user. Kept in memory only; the token is for calls to later APIs.</summary>
public sealed record Session(string Token, TokenClaims Claims);
