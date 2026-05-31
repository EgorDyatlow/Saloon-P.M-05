namespace BeautySalonApp.Models;
public class User
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public string FullName { get; set; }
    public int RoleId { get; set; }
    public int IsActive { get; set; } = 1;
    public string CreatedAt { get; set; }
    public virtual Role Role { get; set; }
}
