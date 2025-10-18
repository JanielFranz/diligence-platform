using System.Text.Json.Serialization;

namespace DiligencePlatform.IAM.Domain.Model.Aggregates;

public class User(string username, string passwordHash)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class. 
    /// </summary>
    public User() : this(string.Empty, string.Empty) {}
    
    public int Id { get; }

    public string Username { get; private set; } = username;
    
    [JsonIgnore] public string PasswordHash { get; private set; } = passwordHash;
    
    
}