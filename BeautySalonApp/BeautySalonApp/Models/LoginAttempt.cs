namespace BeautySalonApp.Models;
public class LoginAttempt
{
    public int Id { get; set; }
    public string UserLogin { get; set; }
    public int IsSuccess { get; set; }
    public string Message { get; set; }
    public string CreatedAt { get; set; }
}
