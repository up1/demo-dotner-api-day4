namespace Api.Features.Login;

public enum AdministrationLevel
{
    All = 0,
    Province = 1,
    District = 2,
}

public sealed record User(
    int Id,
    string Username,
    string PasswordHash,
    AdministrationLevel Level,
    int? AreaOfResponsibility);
