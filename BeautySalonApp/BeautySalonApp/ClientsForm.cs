using System;
using System.Linq;
using System.Windows.Forms;
namespace BeautySalonApp
{
    public partial class ClientsForm : Form
    {
        private readonly BeautySalonApp.Models.User _currentUser;
        public ClientsForm(BeautySalonApp.Models.User currentUser = null)
        {
            _currentUser = currentUser;
            InitializeComponent();
            cmbEntityType.Items.AddRange(new object[] { "Клиенты", "Мастера", "Услуги" });
            cmbEntityType.SelectedIndex = 0;
            ApplyRoleRestrictions();
            LoadEntities();
        }
        private void ApplyRoleRestrictions()
        {
            try
            {
                if (_currentUser == null) return;
                var name = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
                // если клиент — запретить добавление/редактирование/удаление
                if (name.Contains("клиент") || name.Contains("client"))
                {
                    BtnAdd.Enabled = false;
                    BtnEdit.Enabled = false;
                    BtnDelete.Enabled = false;
                }
                else
                {
                    BtnAdd.Enabled = true;
                    BtnEdit.Enabled = true;
                    BtnDelete.Enabled = true;
                }
            }
            catch { }
        }
        private void cmbEntityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEntities();
        }
        private void LoadEntities()
        {
            try
            {
                using var db = new Data.BeautySalonContext();
                switch (cmbEntityType.SelectedItem.ToString())
                {
                    case "Клиенты":
                        dataGridViewClients.DataSource = db.Clients
                            .Select(c => new { c.Id, c.FullName, c.Phone, c.Email, c.BirthDate, c.CreatedAt })
                            .ToList();
                        break;
                    case "Мастера":
                        dataGridViewClients.DataSource = db.Masters
                            .Select(m => new { m.Id, m.FullName, m.Speciality, m.Phone, m.HireDate, m.IsAvailable })
                            .ToList();
                        break;
                    case "Услуги":
                        dataGridViewClients.DataSource = db.Services
                            .Select(s => new { s.Id, s.Name, s.Description, s.Price, s.DurationMin })
                            .ToList();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (_currentUser != null)
            {
                var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
                if (rn == "client" || rn.Contains("client"))
                {
                    MessageBox.Show("У вас нет прав для добавления записей.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            switch (cmbEntityType.SelectedItem.ToString())
            {
                case "Клиенты":
                    {
                        var cd = new ClientDetailForm();
                        if (cd.ShowDialog() == DialogResult.OK) LoadEntities();
                        break;
                    }
                case "Мастера":
                    {
                        var md = new MasterDetailForm();
                        if (md.ShowDialog() == DialogResult.OK) LoadEntities();
                        break;
                    }
                case "Услуги":
                    {
                        var sd = new ServiceDetailForm();
                        if (sd.ShowDialog() == DialogResult.OK) LoadEntities();
                        break;
                    }
            }
        }
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            // server-side RBAC: запрет для роли Client
            if (_currentUser != null)
            {
                var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
                if (rn == "client" || rn.Contains("client"))
                {
                    MessageBox.Show("У вас нет прав для редактирования записей.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            if (dataGridViewClients.CurrentRow == null) return;
            var id = (int)dataGridViewClients.CurrentRow.Cells[0].Value;
            switch (cmbEntityType.SelectedItem.ToString())
            {
                case "Клиенты":
                    var clientForm = new ClientDetailForm(id);
                    if (clientForm.ShowDialog() == DialogResult.OK) LoadEntities();
                    break;
                case "Мастера":
                    var masterForm = new MasterDetailForm(id);
                    if (masterForm.ShowDialog() == DialogResult.OK) LoadEntities();
                    break;
                case "Услуги":
                    var serviceForm = new ServiceDetailForm(id);
                    if (serviceForm.ShowDialog() == DialogResult.OK) LoadEntities();
                    break;
            }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_currentUser != null)
            {
                var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
                if (rn == "client" || rn.Contains("client"))
                {
                    MessageBox.Show("У вас нет прав для удаления записей.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            if (dataGridViewClients.CurrentRow == null) return;
            var id = (int)dataGridViewClients.CurrentRow.Cells[0].Value;
            try
            {
                using var db = new Data.BeautySalonContext();
                switch (cmbEntityType.SelectedItem.ToString())
                {
                    case "Клиенты":
                        var client = db.Clients.Find(id);
                        if (client != null) { db.Clients.Remove(client); db.SaveChanges(); }
                        break;
                    case "Мастера":
                        var master = db.Masters.Find(id);
                        if (master != null) { db.Masters.Remove(master); db.SaveChanges(); }
                        break;
                    case "Услуги":
                        var service = db.Services.Find(id);
                        if (service != null) { db.Services.Remove(service); db.SaveChanges(); }
                        break;
                }
                LoadEntities();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
