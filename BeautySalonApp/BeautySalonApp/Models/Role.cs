using System.Collections.Generic;
namespace BeautySalonApp.Models;
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }
    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public override string ToString()
    {
        return Name;
    }
}
