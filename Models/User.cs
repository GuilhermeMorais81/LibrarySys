using Dapper.Contrib.Extensions;

namespace LibrarySys.Models;

[Table("[User]")]
public class User : Base
{
    public string? Name { get; set; }
    public string? PasswordHash { get; set; }
    public string? Email { get; set; }
    public bool? IsAdmin { get; set; }

    public User() {}

    public User(Guid id, string? name, string? passwordHash, string? email, bool? isAdmin) : base(id)
    {
        Name = name;
        PasswordHash = passwordHash;
        Email = email;
        IsAdmin = isAdmin;
    }
}