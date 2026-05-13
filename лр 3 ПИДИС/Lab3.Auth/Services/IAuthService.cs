namespace Lab3.Auth.Services;

public interface IAuthService
{
    AuthResult Register(string username, string password);
    AuthResult Login(string username, string password);
    AuthResult ChangePassword(string username, string oldPassword, string newPassword);
    IReadOnlyList<string> GetUsers();
    void ClearUsers();
}
