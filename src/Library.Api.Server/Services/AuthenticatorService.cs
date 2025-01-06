
using JustAuthenticator;
using JustAuthenticator.Token;
using System.Security.Claims;
using Library.Models;
using Library.Storage;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Server.Services;

public class Client
{
    public Guid id { get; set; }

    public string password { get; set; }
}

public class AuthenticatorService : IAuthenticatorService<Client, user>
{
    private readonly AppDbContext db;

    private static readonly List<Client> clients = new()
    {
        new Client
        {
            id = Guid.Parse("3da4385d-5166-4c1f-9c4b-49afe82be47e"),
            password = "$2y$12$s06GlIAWL43xAGL9oCBeOecpv1UlQpNBOdg7Le92Xu2.n.esWoJP."
        }
    };

    public AuthenticatorService(AppDbContext db)
    {
        this.db = db;
    }

    public Task<Client?> GetClient(string client_id, IPassword client_secret)
    {
        if (!Guid.TryParse(client_id, out var id))
            return null;

        var client = clients.FirstOrDefault(a => a.id == id);
        if (client == null)
            return null;

        if (!client_secret.Compare(client.password))
            return null;

        return Task.FromResult(client);
    }

    public async Task<user> GetUser(Client client, string username, IPassword password, bool trusted)
    {
        username = username.ToLowerInvariant();

        var user = await db.users.FirstOrDefaultAsync(a => a.email == username);
        if (user == null)
            return null;

        if (!password.Compare(user.password))
            return null;

        return user;
    }

    public Task<ClaimsIdentity> MakeClaims(Client client, user user)
    {
        var claims = new ClaimsIdentity();

        claims.AddClaim(new Claim("user_id", user.id.ToString()));
        claims.AddClaim(new Claim("type", ((int)user.type).ToString()));
        
        claims.AddClaim(new Claim(ClaimTypes.Role, user.type switch
        {
            UserType.ADMIN => "Admin",
            UserType.MANAGER => "Manager",
            _ => throw new InvalidOperationException("Invalid user type.")
        }));

        return Task.FromResult(claims);
    }

    public async Task SaveToken(Client client, user user, ICode token, bool disposable)
    {
        db.tokens.Add(new token
        {
            client_id = client.id,
            id = token.id,
            created_at = DateTimeOffset.UtcNow,
            should_dispose = disposable,
            password = token.password.Hashed,
            user_id = user.id
        });

        await db.SaveChangesAsync();
    }

    public async Task<user?> ValidateToken(Client client, ICode token, bool dispose)
    {
        var code = await db.tokens
            .Include(a => a.user)
            .FirstOrDefaultAsync(a => a.client_id == client.id && a.id == token.id && a.should_dispose == dispose);
        if (code == null)
            return null;

        if (!token.password.Compare(code.password))
            return null;

        if (dispose)
        {
            db.tokens.Remove(code);
            await db.SaveChangesAsync();
        }

        return code.user;
    }
}