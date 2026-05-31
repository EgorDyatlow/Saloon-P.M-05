using System;
using System.Windows.Forms;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class MainForm : Form
{
    private readonly User _currentUser;
    public MainForm(User currentUser = null)
    {
        _currentUser = currentUser;
        InitializeComponent();
        ApplyRoleRestrictions();
        LoadMastersAndServices();
    }
    private void menuClients_Click(object sender, EventArgs e)
    {
        var f = new ClientsForm(_currentUser);
        f.ShowDialog();
    }
    private void menuMasters_Click(object sender, EventArgs e)
    {
        var f = new MastersForm(_currentUser);
        f.ShowDialog();
    }
    private void menuServices_Click(object sender, EventArgs e)
    {
        var f = new ServicesForm(_currentUser);
        f.ShowDialog();
    }
    private void menuLogout_Click(object sender, EventArgs e)
    {
        var login = new LoginForm();
        login.Show();
        this.Close();
    }
    private void ApplyRoleRestrictions()
    {
        try
        {
            if (_currentUser == null) return;
            if (_currentUser.Role != null && _currentUser.Role.Name.ToLower().Contains("клиент"))
            {
                menuClients.Enabled = false;
                menuMasters.Enabled = false;
                menuServices.Enabled = false;
                btnCrud.Visible = false;
            }
            else
            {
                btnCrud.Visible = true;
            }
        }
        catch { }
    }
    private void btnCrud_Click(object sender, EventArgs e)
    {
        var f = new ClientsForm(_currentUser);
        f.ShowDialog();
    }
    private void LoadMastersAndServices()
    {
        try
        {
            using var db = new BeautySalonApp.Data.BeautySalonContext();
            var masters = db.Masters.ToList();
            comboMasters.DisplayMember = "FullName";
            comboMasters.ValueMember = "Id";
            comboMasters.Items.Clear();
            foreach (var m in masters)
                comboMasters.Items.Add(m);
            if (comboMasters.Items.Count > 0) comboMasters.SelectedIndex = 0;
            var services = db.Services.ToList();
            comboServicesMain.DisplayMember = "Name";
            comboServicesMain.ValueMember = "Id";
            comboServicesMain.Items.Clear();
            foreach (var s in services)
                comboServicesMain.Items.Add(s);
            if (comboServicesMain.Items.Count > 0) comboServicesMain.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке мастеров/услуг: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void btnBook_Click(object sender, EventArgs e)
    {
        if (comboMasters.SelectedItem == null || comboServicesMain.SelectedItem == null)
        {
            MessageBox.Show("Выберите мастера и услугу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var master = comboMasters.SelectedItem as BeautySalonApp.Models.Master;
        var service = comboServicesMain.SelectedItem as BeautySalonApp.Models.Service;
        if (master == null || service == null)
        {
            MessageBox.Show("Выберите мастера и услугу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var date = datePicker.Value.Date + timePicker.Value.TimeOfDay;
        try
        {
            using var db = new BeautySalonApp.Data.BeautySalonContext();
            BeautySalonApp.Models.Client client = null;
            if (_currentUser != null)
            {
                client = db.Clients.FirstOrDefault(c => c.FullName == _currentUser.FullName);
            }
            if (client == null)
            {
                MessageBox.Show("Не найден клиент для записи. Убедитесь, что ваш профиль клиента создан.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var appointment = new BeautySalonApp.Models.Appointment
            {
                ClientId = client.Id,
                MasterId = master.Id,
                ServiceId = service.Id,
                AppointedAt = date.ToString("yyyy-MM-ddTHH:mm:ss"),
                CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                Status = "scheduled",
                Notes = ""
            };
            db.Appointments.Add(appointment);
            db.SaveChanges();
            MessageBox.Show("Запись успешно создана.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при создании записи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void lblSelectMaster_Click(object sender, EventArgs e)
    {
    }
    private void lblSelectService_Click(object sender, EventArgs e)
    {
    }
}
