using System.ComponentModel.DataAnnotations.Schema;

namespace NotatnikAPI.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    [NotMapped]
    public string Password
    {
        get => PasswordHash;
        set => PasswordHash = value;
    }
}