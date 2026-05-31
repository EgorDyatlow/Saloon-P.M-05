using System;
using System.Linq;
using System.Windows.Forms;
using BeautySalonApp.Models;
namespace BeautySalonApp
{
    public partial class MainForm 
    {
        public void ConfigureForUser(User user)
        {
            try
            {
                bool isClient = string.Equals(user?.Role?.Name, "Client", StringComparison.OrdinalIgnoreCase);
                if (!isClient) return;
                var toDisable = new[]
                {
                    "btnAddClient", "btnEditClient", "btnDeleteClient",
                    "btnAddService", "btnEditService", "btnDeleteService",
                    "btnAddMaster", "btnEditMaster", "btnDeleteMaster",
                    "btnManageUsers", "btnAdminPanel"
                };
                foreach (var name in toDisable)
                {
                    var ctrls = this.Controls.Find(name, true);
                    if (ctrls != null && ctrls.Length > 0)
                    {
                        foreach (var c in ctrls)
                        {
                            if (c is Control cc)
                            {
                                cc.Enabled = false;
                                cc.Visible = false; 
                            }
                        }
                    }
                }
                foreach (Control c in this.Controls)
                {
                    if (c is MenuStrip ms)
                    {
                        foreach (ToolStripItem item in ms.Items)
                        {
                            DisableMenuItemRecursive(item);
                        }
                    }
                    if (c is Button b)
                    {
                        if (string.Equals(b.Name, "btnCRUD", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(b.Text, "CRUD", StringComparison.OrdinalIgnoreCase))
                        {
                            b.Enabled = false;
                            b.Visible = false;
                        }
                    }
                }
            }
            catch
            {
            }
        }
        private void DisableMenuItemRecursive(ToolStripItem item)
        {
            try
            {
                if (item == null) return;
                var text = item.Text ?? string.Empty;
                var name = item.Name ?? string.Empty;
                if (text.IndexOf("Клиент", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("Клиенты", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("Мастер", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("Мастера", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("Услуга", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("Услуги", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    string.Equals(name, "clientsToolStripMenuItem", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, "mastersToolStripMenuItem", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(name, "servicesToolStripMenuItem", StringComparison.OrdinalIgnoreCase))
                {
                    item.Enabled = false;
                    item.Visible = false;
                }
                if (item is ToolStripMenuItem tsi && tsi.DropDownItems != null)
                {
                    foreach (ToolStripItem sub in tsi.DropDownItems)
                    {
                        DisableMenuItemRecursive(sub);
                    }
                }
            }
            catch { }
        }
    }
}
