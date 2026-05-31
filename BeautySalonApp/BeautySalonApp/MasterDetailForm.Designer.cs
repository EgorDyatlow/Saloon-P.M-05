namespace BeautySalonApp;
partial class MasterDetailForm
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
        lblSpecialty = new System.Windows.Forms.Label();
        txtSpecialty = new System.Windows.Forms.TextBox();
        lblPhone = new System.Windows.Forms.Label();
        txtPhone = new System.Windows.Forms.TextBox();
        lblHireDate = new System.Windows.Forms.Label();
        txtHireDate = new System.Windows.Forms.TextBox();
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
        lblSpecialty.AutoSize = true;
        lblSpecialty.Location = new System.Drawing.Point(12, 59);
        lblSpecialty.Name = "lblSpecialty";
        lblSpecialty.Size = new System.Drawing.Size(68, 15);
        lblSpecialty.TabIndex = 2;
        lblSpecialty.Text = "Специальность";
        txtSpecialty.Location = new System.Drawing.Point(12, 77);
        txtSpecialty.Name = "txtSpecialty";
        txtSpecialty.Size = new System.Drawing.Size(260, 23);
        txtSpecialty.TabIndex = 3;
        lblPhone.AutoSize = true;
        lblPhone.Location = new System.Drawing.Point(12, 103);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new System.Drawing.Size(77, 15);
        lblPhone.TabIndex = 4;
        lblPhone.Text = "Телефон";
        txtPhone.Location = new System.Drawing.Point(12, 121);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new System.Drawing.Size(260, 23);
        txtPhone.TabIndex = 5;
        lblHireDate.AutoSize = true;
        lblHireDate.Location = new System.Drawing.Point(12, 147);
        lblHireDate.Name = "lblHireDate";
        lblHireDate.Size = new System.Drawing.Size(79, 15);
        lblHireDate.TabIndex = 6;
        lblHireDate.Text = "Дата приема";
        txtHireDate.Location = new System.Drawing.Point(12, 165);
        txtHireDate.Name = "txtHireDate";
        txtHireDate.Size = new System.Drawing.Size(260, 23);
        txtHireDate.TabIndex = 7;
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
        Controls.Add(txtHireDate);
        Controls.Add(lblHireDate);
        Controls.Add(txtPhone);
        Controls.Add(lblPhone);
        Controls.Add(txtSpecialty);
        Controls.Add(lblSpecialty);
        Controls.Add(txtFullName);
        Controls.Add(lblFullName);
        Name = "MasterDetailForm";
        Text = "Детали мастера";
        ResumeLayout(false);
        PerformLayout();
    }
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblSpecialty;
    private System.Windows.Forms.TextBox txtSpecialty;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblHireDate;
    private System.Windows.Forms.TextBox txtHireDate;
    private System.Windows.Forms.Button BtnSave;
    private System.Windows.Forms.Button BtnCancel;
}
