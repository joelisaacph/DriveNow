using DriveNow.Authentication;

namespace DriveNow.Services;

public class AuthService(DriveNowAuthStateProvider stateProvider, CustomerAccountStore accounts)
{
    public const string AdminUsername = "admin";
    public const string AdminPassword = "DriveNow123!";

    public bool Login(string username, string password)
    {
        if (string.Equals(username?.Trim(), AdminUsername, StringComparison.OrdinalIgnoreCase)
            && password == AdminPassword)
        {
            stateProvider.SignIn(AdminUsername, "Admin");
            return true;
        }

        if (accounts.Validate(username, password))
        {
            stateProvider.SignIn(username.Trim(), "Customer");
            return true;
        }

        return false;
    }

    public bool Register(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || password.Length < 6)
            return false;

        return accounts.Register(email, password);
    }

    public void Logout() => stateProvider.SignOut();
}
