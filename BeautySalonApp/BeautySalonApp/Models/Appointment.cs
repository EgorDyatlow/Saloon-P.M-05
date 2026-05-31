namespace BeautySalonApp.Models;
public class Appointment
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int MasterId { get; set; }
    public int ServiceId { get; set; }
    public string AppointedAt { get; set; }
    public string CreatedAt { get; set; }
    public string Status { get; set; } = "scheduled";
    public string Notes { get; set; } = "";
    public virtual Client Client { get; set; }
    public virtual Master Master { get; set; }
    public virtual Service Service { get; set; }
}
