using System.Windows.Forms;
using System.Drawing;
namespace BeautySalonApp;
partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        this.lblTitle = new Label();
        this.lblLogin = new Label();
        this.txtLogin = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.btnRegister = new Button();
        this.lblCaptcha = new Label();
        this.lblCaptchaValue = new Label();
        this.txtCaptcha = new TextBox();
        this.chbNotRobot = new CheckBox();
        this.SuspendLayout();
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.lblTitle.Location = new Point(30, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(133, 25);
        this.lblTitle.Text = "Авторизация";
        this.lblLogin.AutoSize = true;
        this.lblLogin.Location = new Point(32, 65);
        this.lblLogin.Name = "lblLogin";
        this.lblLogin.Size = new Size(81, 13);
        this.lblLogin.Text = "Email (логин):";
        this.txtLogin.Location = new Point(35, 85);
        this.txtLogin.Name = "txtLogin";
        this.txtLogin.Size = new Size(260, 20);
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new Point(32, 120);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(48, 13);
        this.lblPassword.Text = "Пароль:";
        this.txtPassword.Location = new Point(35, 140);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.Size = new Size(260, 20);
        this.btnLogin.Location = new Point(35, 185);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new Size(260, 30);
        this.btnLogin.Text = "Вход";
        this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
        this.btnRegister.Location = new Point(35, 225);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.Size = new Size(260, 30);
        this.btnRegister.Text = "Регистрация";
        this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
        this.lblCaptcha.AutoSize = true;
        this.lblCaptcha.Location = new Point(35, 270);
        this.lblCaptcha.Name = "lblCaptcha";
        this.lblCaptcha.Size = new Size(124, 13);
        this.lblCaptcha.Text = "Код с картинки (капча):";
        this.lblCaptcha.Visible = false;
        this.lblCaptchaValue.AutoSize = true;
        this.lblCaptchaValue.Location = new Point(165, 270);
        this.lblCaptchaValue.Name = "lblCaptchaValue";
        this.lblCaptchaValue.Size = new Size(80, 13);
        this.lblCaptchaValue.Text = "";
        this.lblCaptchaValue.Visible = false;
        this.txtCaptcha.Location = new Point(35, 290);
        this.txtCaptcha.Name = "txtCaptcha";
        this.txtCaptcha.Size = new Size(260, 20);
        this.txtCaptcha.Visible = false;
        this.chbNotRobot.AutoSize = true;
        this.chbNotRobot.Location = new Point(35, 320);
        this.chbNotRobot.Name = "chbNotRobot";
        this.chbNotRobot.Size = new Size(84, 17);
        this.chbNotRobot.Text = "Я не робот";
        this.chbNotRobot.Visible = false;
        this.ClientSize = new Size(334, 340);
        this.Controls.Add(this.txtCaptcha);
        this.Controls.Add(this.lblCaptchaValue);
        this.Controls.Add(this.lblCaptcha);
        this.Controls.Add(this.chbNotRobot);
        this.Controls.Add(this.btnRegister);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtLogin);
        this.Controls.Add(this.lblLogin);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Авторизация";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
    private Label lblTitle;
    private Label lblLogin;
    private TextBox txtLogin;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnRegister;
    private Label lblCaptcha;
    private Label lblCaptchaValue;
    private TextBox txtCaptcha;
    private CheckBox chbNotRobot;
}
