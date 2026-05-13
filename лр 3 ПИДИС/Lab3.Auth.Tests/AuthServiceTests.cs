using Xunit;
using Xunit;
using Lab3.Auth; 
using Lab3.Auth.Services;
namespace Lab3.Auth.Tests;
public class AuthServiceTests
{
    private readonly IAuthService _svc;
    public AuthServiceTests()
    {
        _svc = new AuthService();
    }
    [Fact]
    public void Register_ValidData_ReturnsSuccess()
    {
        var result = _svc.Register("alice", "secret123");
        Assert.True(result.Success);
    }
    [Fact]
    public void Register_Duplicate_ReturnsFail()
    {
        _svc.Register("alice", "secret123");
        var result = _svc.Register("alice", "otherpass1");

        Assert.False(result.Success);
        Assert.Contains("уже существует", result.Message, StringComparison.OrdinalIgnoreCase);
    }
    [Fact]
    public void Login_ValidCredentials_ReturnsSuccess()
    {
        _svc.Register("alice", "secret123");
        var result = _svc.Login("alice", "secret123");
        Assert.True(result.Success);
        Assert.Contains("alice", result.Message, StringComparison.OrdinalIgnoreCase);
    }
    [Fact]
    public void Login_WrongPassword_ReturnsFail()
    {
        _svc.Register("alice", "secret123");
        var result = _svc.Login("alice", "wrongpass");
        Assert.False(result.Success);
    }
    [Fact]
    public void ChangePassword_Valid_ReturnsSuccess()
    {
        _svc.Register("alice", "secret123");
        var result = _svc.ChangePassword("alice", "secret123", "newsecret1");
        Assert.True(result.Success);
        var login = _svc.Login("alice", "newsecret1");
        Assert.True(login.Success);
    }
    [Theory]
    [InlineData("", "password123")]
    [InlineData("u", "password123")]
    [InlineData("bad user!", "pass123")]
    public void Register_InvalidUsername_ReturnsFail(string username, string password)
    {
        var result = _svc.Register(username, password);
        Assert.False(result.Success);
    }
}