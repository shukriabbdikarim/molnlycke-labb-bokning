namespace Labbportalen.Domain;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public static class Roles
{
    public const string Researcher = "Researcher";
    public const string LabManager = "LabManager";
    public const string Admin = "Admin";
}
