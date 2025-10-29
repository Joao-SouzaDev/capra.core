namespace capra.core.domain.Entities;

public class Usuario
{
    public int Id { get; private set; }
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string Nome { get; private set; }

    public string PasswordHash { get; private set; }

    public Usuario(Guid id, string username, string email, string passwordHash, string nome )
    {
        Id = id;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        Nome = nome;
    }
}