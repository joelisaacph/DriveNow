using System.Collections.Concurrent;

namespace DriveNow.Services;

// Demo accounts are kept in memory while the app is running.
public class CustomerAccountStore
{
    private readonly ConcurrentDictionary<string, string> accounts =
        new(StringComparer.OrdinalIgnoreCase);

    public bool Register(string email, string password)
        => accounts.TryAdd(email.Trim(), password);

    public bool Validate(string email, string password)
        => accounts.TryGetValue(email.Trim(), out var savedPassword)
           && savedPassword == password;
}
