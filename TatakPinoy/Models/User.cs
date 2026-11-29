namespace TatakPinoy.Models;

/// <summary>One row of Users (SRS Section 9).</summary>
public sealed class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public byte[] PasswordHash { get; set; } = [];
    public byte[] Salt { get; set; } = [];
    public string Phone { get; set; } = "";
    public Role Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
