using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp.Services
{
    public class AuthService
    {
        private const int MAX_FAILED_ATTEMPTS = 3;
        private const int BLOCK_SECONDS = 10;
        public AuthService()
        {
        }
        public User Login(string login, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (IsLoginBlocked(login, out int remaining))
            {
                errorMessage = $"Слишком много неудачных попыток. Попробуйте через {remaining} сек.";
                return null;
            }
            using var db = new BeautySalonContext();
            try
            {
                var user = db.Users.Include(u => u.Role).FirstOrDefault(u => u.Login == login);
                if (user == null)
                {
                    RecordAttempt(login, false, "Пользователь не найден");
                    errorMessage = "Неверный логин или пароль.";
                    return null;
                }
                string inputHash = PasswordHasher.ComputeHash(password, user.PasswordSalt);
                if (inputHash != user.PasswordHash)
                {
                    RecordAttempt(login, false, "Неверный пароль");
                    errorMessage = "Неверный логин или пароль.";
                    return null;
                }
                RecordAttempt(login, true, "Успешный вход");
                return user;
            }
            catch (Exception ex)
            {
                errorMessage = "Ошибка при подключении к базе данных.";
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public bool Register(string login, string password, string fullName, int roleId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                errorMessage = "Все поля обязательны.";
                return false;
            }
            using var db = new BeautySalonContext();
            try
            {
                db.Database.EnsureCreated();
                var defaults = new[] { "Admin", "Operator", "Client" };
                foreach (var rn in defaults)
                {
                    if (!db.Roles.Any(r => r.Name == rn)) db.Roles.Add(new Role { Name = rn });
                }
                db.SaveChanges();

                if (db.Users.Any(u => u.Login == login))
                {
                    errorMessage = "Логин уже занят.";
                    return false;
                }
                var selectedRole = db.Roles.FirstOrDefault(r => r.Id == roleId) ?? db.Roles.FirstOrDefault(r => r.Name == "Client");
                string salt = PasswordHasher.GenerateSalt();
                string hash = PasswordHasher.ComputeHash(password, salt);
                var newUser = new User
                {
                    Login = login,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    FullName = fullName,
                    RoleId = selectedRole != null ? selectedRole.Id : 0,
                    IsActive = 1,
                    CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                };
                db.Users.Add(newUser);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
        private void RecordAttempt(string login, bool isSuccess, string message)
        {
            try
            {
                using var db = new BeautySalonContext();
                var attempt = new LoginAttempt
                {
                    UserLogin = login,
                    IsSuccess = isSuccess ? 1 : 0,
                    Message = message,
                    CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                };
                db.LoginAttempts.Add(attempt);
                db.SaveChanges();
            }
            catch { }
        }
        public bool IsLoginBlocked(string login, out int remainingSeconds)
        {
            remainingSeconds = 0;
            try
            {
                using var db = new BeautySalonContext();
                var oneHourAgo = DateTime.Now.AddHours(-1);
                var failed = db.LoginAttempts
                    .Where(la => la.UserLogin == login && la.IsSuccess == 0)
                    .AsEnumerable()
                    .Where(la => DateTime.Parse(la.CreatedAt) > oneHourAgo)
                    .OrderByDescending(la => DateTime.Parse(la.CreatedAt))
                    .ToList();
                if (failed.Count >= MAX_FAILED_ATTEMPTS)
                {
                    var thirdTime = DateTime.Parse(failed[MAX_FAILED_ATTEMPTS - 1].CreatedAt);
                    var blockedUntil = thirdTime.AddSeconds(BLOCK_SECONDS);
                    if (DateTime.Now < blockedUntil)
                    {
                        remainingSeconds = (int)(blockedUntil - DateTime.Now).TotalSeconds;
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }
}
