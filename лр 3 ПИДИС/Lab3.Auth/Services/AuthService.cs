using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab3.Auth.Services;

public record AuthResult(bool Success, string Message);

public class AuthService : IAuthService
{
    private readonly ConcurrentDictionary<string, string> _users = new();

    private static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static bool IsValidUsername(string username) =>
        Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$", RegexOptions.None, TimeSpan.FromMilliseconds(100));

    private static bool IsValidPassword(string password) => password.Length >= 6;

    public AuthResult Register(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return new AuthResult(false, "Логин и пароль обязательны");

        if (!IsValidUsername(username))
            return new AuthResult(false, "Некорректный логин");

        if (!IsValidPassword(password))
            return new AuthResult(false, "Пароль слишком короткий");

        if (!_users.TryAdd(username, Hash(password)))
            return new AuthResult(false, "Пользователь уже существует");

        return new AuthResult(true, "Регистрация успешна");
    }

    public AuthResult Login(string username, string password)
    {
        if (!_users.TryGetValue(username, out var storedHash))
            return new AuthResult(false, "Неверный логин или пароль");

        if (storedHash != Hash(password))
            return new AuthResult(false, "Неверный логин или пароль");

        return new AuthResult(true, $"Добро пожаловать, {username}!");
    }

    public AuthResult ChangePassword(string username, string oldPassword, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
            return new AuthResult(false, "Заполните все поля");

        if (!_users.TryGetValue(username, out var storedHash))
            return new AuthResult(false, "Пользователь не найден");

        if (storedHash != Hash(oldPassword))
            return new AuthResult(false, "Неверный текущий пароль");

        if (!IsValidPassword(newPassword))
            return new AuthResult(false, "Новый пароль слишком короткий");

        if (!_users.TryUpdate(username, Hash(newPassword), storedHash))
            return new AuthResult(false, "Не удалось обновить пароль");

        return new AuthResult(true, "Пароль изменён");
    }

    public IReadOnlyList<string> GetUsers() => _users.Keys.OrderBy(x => x).ToList();

    public void ClearUsers() => _users.Clear();
}
