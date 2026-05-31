using System;
using System.Windows.Forms;
using BeautySalonApp.Services; 
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class RegisterForm : Form
{
    private readonly AuthService _authService;
    public RegisterForm()
    {
        InitializeComponent();
        _authService = new AuthService();
        LoadRoles();
    }
    private void LoadRoles()
    {
        try
        {
            using var db = new BeautySalonContext();
            db.Database.EnsureCreated();
            var defaults = new[] { "Admin", "Operator", "Client" };
            foreach (var rn in defaults)
            {
                if (!db.Roles.Any(r => r.Name == rn)) db.Roles.Add(new Models.Role { Name = rn });
            }
            db.SaveChanges();

            var roles = db.Roles.Where(r => defaults.Contains(r.Name)).ToList();
            comboRoles.Items.Clear();
            foreach (var role in roles)
            {
                comboRoles.Items.Add(role);
            }
            if (comboRoles.Items.Count > 0)
                comboRoles.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"LoadRoles error: {ex.Message}");
        }
    }
    private void BtnRegister_Click(object sender, EventArgs e)
    {
        string fullName = txtFullName.Text.Trim();
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text;
        string confirmPassword = txtConfirmPassword.Text;
        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Заполните все текстовые поля!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (password != confirmPassword)
        {
            MessageBox.Show("Введенные пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (!chbNotRobot.Checked)
        {
            MessageBox.Show("Необходимо подтвердить, что вы не робот!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int selectedRoleId = comboRoles.SelectedItem is Role r ? r.Id : 0;
        if (_authService.Register(login, password, fullName, selectedRoleId, out string error))
        {
            MessageBox.Show("Регистрация успешно завершена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }
        else
        {
            MessageBox.Show(error, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void LnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        LoginForm loginForm = new LoginForm();
        loginForm.Show();
        this.Hide();
    }
}
