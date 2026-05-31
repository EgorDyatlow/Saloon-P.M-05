using System.Collections.Generic;
namespace BeautySalonApp.Models;
public class Master
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Speciality { get; set; }
    public string Phone { get; set; }
    public string HireDate { get; set; }
    public int IsAvailable { get; set; } = 1;
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
