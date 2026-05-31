using System.Collections.Generic;
namespace BeautySalonApp.Models;
public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string BirthDate { get; set; }
    public string CreatedAt { get; set; }
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
