using System.Windows.Forms;
using System.Drawing;
namespace BeautySalonApp;
public partial class RegisterForm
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
        this.lblFullName = new Label();
        this.txtFullName = new TextBox();
        this.lblLogin = new Label();
        this.txtLogin = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.lblConfirmPassword = new Label();
        this.txtConfirmPassword = new TextBox();
        this.chbNotRobot = new CheckBox();
        this.btnRegister = new Button();
        this.lnkLogin = new LinkLabel();
        this.SuspendLayout();
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.lblTitle.Location = new Point(30, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(129, 25);
        this.lblTitle.Text = "Регистрация";
        this.lblFullName.AutoSize = true;
        this.lblFullName.Location = new Point(32, 65);
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Size = new Size(107, 13);
        this.lblFullName.Text = "ФИО (Полное имя):";
        this.txtFullName.Location = new Point(35, 85);
        this.txtFullName.Name = "txtFullName";
        this.txtFullName.Size = new Size(260, 20);
        this.lblLogin.AutoSize = true;
        this.lblLogin.Location = new Point(32, 120);
        this.lblLogin.Name = "lblLogin";
        this.lblLogin.Size = new Size(81, 13);
        this.lblLogin.Text = "E-mail (логин):";
        this.txtLogin.Location = new Point(35, 140);
        this.txtLogin.Name = "txtLogin";
        this.txtLogin.Size = new Size(260, 20);
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new Point(32, 175);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(48, 13);
        this.lblPassword.Text = "Пароль:";
        this.txtPassword.Location = new Point(35, 195);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '*';
        this.txtPassword.Size = new Size(260, 20);
        this.lblConfirmPassword.AutoSize = true;
        this.lblConfirmPassword.Location = new Point(32, 230);
        this.lblConfirmPassword.Name = "lblConfirmPassword";
        this.lblConfirmPassword.Size = new Size(103, 13);
        this.lblConfirmPassword.Text = "Повторить пароль:";
        this.txtConfirmPassword.Location = new Point(35, 250);
        this.txtConfirmPassword.Name = "txtConfirmPassword";
        this.txtConfirmPassword.PasswordChar = '*';
        this.txtConfirmPassword.Size = new Size(260, 20);
        this.chbNotRobot.AutoSize = true;
        this.chbNotRobot.Location = new Point(35, 295);
        this.chbNotRobot.Name = "chbNotRobot";
        this.chbNotRobot.Size = new Size(84, 17);
        this.chbNotRobot.Text = "Я не робот";
        this.comboRoles = new ComboBox();
        this.comboRoles.DropDownStyle = ComboBoxStyle.DropDownList;
        this.comboRoles.Location = new Point(35, 320);
        this.comboRoles.Name = "comboRoles";
        this.comboRoles.Size = new Size(260, 23);
        this.comboRoles.TabIndex = 9;
        this.btnRegister.Location = new Point(35, 355);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.Size = new Size(260, 30);
        this.btnRegister.Text = "Зарегистрироваться";
        this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
        this.lnkLogin.AutoSize = true;
        this.lnkLogin.Location = new Point(95, 415);
        this.lnkLogin.Name = "lnkLogin";
        this.lnkLogin.Size = new Size(137, 13);
        this.lnkLogin.Text = "Уже есть аккаунт? Войти";
        this.lnkLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkLogin_LinkClicked);
        this.AutoScaleDimensions = new SizeF(6F, 13F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(334, 461);
        this.Controls.Add(this.lnkLogin);
        this.Controls.Add(this.btnRegister);
        this.Controls.Add(this.comboRoles);
        this.Controls.Add(this.chbNotRobot);
        this.Controls.Add(this.txtConfirmPassword);
        this.Controls.Add(this.lblConfirmPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtLogin);
        this.Controls.Add(this.lblLogin);
        this.Controls.Add(this.txtFullName);
        this.Controls.Add(this.lblFullName);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Name = "RegisterForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Регистрация";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
    private Label lblTitle;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblLogin;
    private TextBox txtLogin;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblConfirmPassword;
    private TextBox txtConfirmPassword;
    private CheckBox chbNotRobot;
    private ComboBox comboRoles;
    private Button btnRegister;
    private LinkLabel lnkLogin;
}
