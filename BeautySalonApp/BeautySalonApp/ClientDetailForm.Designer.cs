namespace BeautySalonApp;
partial class ClientDetailForm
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
        lblFullName = new System.Windows.Forms.Label();
        txtFullName = new System.Windows.Forms.TextBox();
        lblPhone = new System.Windows.Forms.Label();
        txtPhone = new System.Windows.Forms.TextBox();
        lblEmail = new System.Windows.Forms.Label();
        txtEmail = new System.Windows.Forms.TextBox();
        lblBirthDate = new System.Windows.Forms.Label();
        txtBirthDate = new System.Windows.Forms.TextBox();
        BtnSave = new System.Windows.Forms.Button();
        BtnCancel = new System.Windows.Forms.Button();
        SuspendLayout();
        lblFullName.AutoSize = true;
        lblFullName.Location = new System.Drawing.Point(12, 15);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new System.Drawing.Size(32, 15);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "ФИО";
        txtFullName.Location = new System.Drawing.Point(12, 33);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new System.Drawing.Size(260, 23);
        txtFullName.TabIndex = 1;
        lblPhone.AutoSize = true;
        lblPhone.Location = new System.Drawing.Point(12, 59);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new System.Drawing.Size(77, 15);
        lblPhone.TabIndex = 2;
        lblPhone.Text = "Телефон";
        txtPhone.Location = new System.Drawing.Point(12, 77);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new System.Drawing.Size(260, 23);
        txtPhone.TabIndex = 3;
        lblEmail.AutoSize = true;
        lblEmail.Location = new System.Drawing.Point(12, 103);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new System.Drawing.Size(41, 15);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email";
        txtEmail.Location = new System.Drawing.Point(12, 121);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new System.Drawing.Size(260, 23);
        txtEmail.TabIndex = 5;
        lblBirthDate.AutoSize = true;
        lblBirthDate.Location = new System.Drawing.Point(12, 147);
        lblBirthDate.Name = "lblBirthDate";
        lblBirthDate.Size = new System.Drawing.Size(78, 15);
        lblBirthDate.TabIndex = 6;
        lblBirthDate.Text = "Дата рожденияя";
        txtBirthDate.Location = new System.Drawing.Point(12, 165);
        txtBirthDate.Name = "txtBirthDate";
        txtBirthDate.Size = new System.Drawing.Size(260, 23);
        txtBirthDate.TabIndex = 7;
        BtnSave.Location = new System.Drawing.Point(12, 194);
        BtnSave.Name = "BtnSave";
        BtnSave.Size = new System.Drawing.Size(75, 23);
        BtnSave.TabIndex = 8;
        BtnSave.Text = "Сохранить";
        BtnSave.UseVisualStyleBackColor = true;
        BtnSave.Click += BtnSave_Click;
        BtnCancel.Location = new System.Drawing.Point(93, 194);
        BtnCancel.Name = "BtnCancel";
        BtnCancel.Size = new System.Drawing.Size(75, 23);
        BtnCancel.TabIndex = 9;
        BtnCancel.Text = "Отмена";
        BtnCancel.UseVisualStyleBackColor = true;
        BtnCancel.Click += BtnCancel_Click;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(284, 229);
        Controls.Add(BtnCancel);
        Controls.Add(BtnSave);
        Controls.Add(txtBirthDate);
        Controls.Add(lblBirthDate);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(txtPhone);
        Controls.Add(lblPhone);
        Controls.Add(txtFullName);
        Controls.Add(lblFullName);
        Name = "ClientDetailForm";
        Text = "Детали клиента";
        ResumeLayout(false);
        PerformLayout();
    }
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblBirthDate;
    private System.Windows.Forms.TextBox txtBirthDate;
    private System.Windows.Forms.Button BtnSave;
    private System.Windows.Forms.Button BtnCancel;
}
