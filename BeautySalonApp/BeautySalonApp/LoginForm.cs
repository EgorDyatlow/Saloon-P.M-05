using System;
using System.Linq;
using System.Windows.Forms;
using BeautySalonApp.Services;
namespace BeautySalonApp;
public partial class LoginForm : Form
{
    private readonly AuthService _authService;
    private readonly System.Windows.Forms.Timer _lockoutTimer;
    private string _captchaValue;
    public LoginForm()
    {
        InitializeComponent();
        _authService = new AuthService();
        _lockoutTimer = new System.Windows.Forms.Timer();
        _lockoutTimer.Interval = 1000; 
        _lockoutTimer.Tick += LockoutTimer_Tick;
    }
    private void BtnLogin_Click(object sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string password = txtPassword.Text;
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Введите логин и пароль!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_authService.IsLoginBlocked(login, out int remainingSeconds))
        {
            MessageBox.Show($"Слишком много неудачных попыток. Попробуйте через {remainingSeconds} сек.", "Доступ заблокирован", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using (var db = new Data.BeautySalonContext())
        {
            var oneHourAgo = DateTime.Now.AddHours(-1);
            var failedCount = db.LoginAttempts
                .Where(a => a.UserLogin == login && a.IsSuccess == 0)
                .AsEnumerable()
                .Count(a => DateTime.Parse(a.CreatedAt) > oneHourAgo);
            if (failedCount >= 3)
            {
                if (!chbNotRobot.Checked)
                {
                    GenerateCaptcha();
                    MessageBox.Show("Пожалуйста, подтвердите, что вы не робот, поставив галочку.", "Капча", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chbNotRobot.Visible = true;
                    return;
                }
            }
        }
        var user = _authService.Login(login, password, out string error);
        if (user != null)
        {
            var main = new MainForm(user);
            main.ConfigureForUser(user);
            main.Show();
            this.Hide();
            return;
        }
        else
        {
            MessageBox.Show(error, "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            using (var db = new Data.BeautySalonContext())
            {
                var oneHourAgo = DateTime.Now.AddHours(-1);
                var failedCount = db.LoginAttempts
                    .Where(a => a.UserLogin == login && a.IsSuccess == 0)
                    .AsEnumerable()
                    .Count(a => DateTime.Parse(a.CreatedAt) > oneHourAgo);
                if (failedCount >= 3)
                {
                    chbNotRobot.Visible = true;
                    MessageBox.Show($"Вы вошли в систему неправильно 3 раза. Поставьте галочку 'Я не робот' чтобы продолжить или подождите блокировку.", "Заблокировано", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
    private void GenerateCaptcha()
    {
        var rand = new Random();
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        char[] buf = new char[5];
        for (int i = 0; i < buf.Length; i++) buf[i] = chars[rand.Next(chars.Length)];
        _captchaValue = new string(buf);
        lblCaptchaValue.Text = _captchaValue;
        txtCaptcha.Visible = true;
        lblCaptcha.Visible = true;
        lblCaptchaValue.Visible = true;
    }
    private void StartLockoutTimer(string login, int remainingSeconds)
    {
        _lockoutTimer.Tag = new { Login = login, RemainingSeconds = remainingSeconds };
        btnLogin.Enabled = false;
        _lockoutTimer.Start();
    }
    private void LockoutTimer_Tick(object sender, EventArgs e)
    {
        dynamic tag = _lockoutTimer.Tag;
        string login = tag.Login;
        if (_authService.IsLoginBlocked(login, out int remainingSeconds))
        {
            btnLogin.Text = $"Подождите ({remainingSeconds}с)";
        }
        else
        {
            _lockoutTimer.Stop();
            btnLogin.Enabled = true;
            btnLogin.Text = "Вход";
        }
    }
    private void BtnRegister_Click(object sender, EventArgs e)
    {
        RegisterForm registerForm = new RegisterForm();
        registerForm.Show();
        this.Hide();
    }
}
