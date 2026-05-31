namespace BeautySalonApp;
partial class ServiceDetailForm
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
        lblName = new System.Windows.Forms.Label();
        txtName = new System.Windows.Forms.TextBox();
        lblDescription = new System.Windows.Forms.Label();
        txtDescription = new System.Windows.Forms.TextBox();
        lblPrice = new System.Windows.Forms.Label();
        txtPrice = new System.Windows.Forms.TextBox();
        lblDuration = new System.Windows.Forms.Label();
        txtDuration = new System.Windows.Forms.TextBox();
        BtnSave = new System.Windows.Forms.Button();
        BtnCancel = new System.Windows.Forms.Button();
        SuspendLayout();
        lblName.AutoSize = true;
        lblName.Location = new System.Drawing.Point(12, 15);
        lblName.Name = "lblName";
        lblName.Size = new System.Drawing.Size(73, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Название";
        txtName.Location = new System.Drawing.Point(12, 33);
        txtName.Name = "txtName";
        txtName.Size = new System.Drawing.Size(260, 23);
        txtName.TabIndex = 1;
        lblDescription.AutoSize = true;
        lblDescription.Location = new System.Drawing.Point(12, 59);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new System.Drawing.Size(83, 15);
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Описание";
        txtDescription.Location = new System.Drawing.Point(12, 77);
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new System.Drawing.Size(260, 60);
        txtDescription.Multiline = true;
        txtDescription.TabIndex = 3;
        lblPrice.AutoSize = true;
        lblPrice.Location = new System.Drawing.Point(12, 140);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new System.Drawing.Size(31, 15);
        lblPrice.TabIndex = 4;
        lblPrice.Text = "Цена";
        txtPrice.Location = new System.Drawing.Point(12, 158);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new System.Drawing.Size(260, 23);
        txtPrice.TabIndex = 5;
        lblDuration.AutoSize = true;
        lblDuration.Location = new System.Drawing.Point(12, 184);
        lblDuration.Name = "lblDuration";
        lblDuration.Size = new System.Drawing.Size(114, 15);
        lblDuration.TabIndex = 6;
        lblDuration.Text = "Длительность (мин)";
        txtDuration.Location = new System.Drawing.Point(12, 202);
        txtDuration.Name = "txtDuration";
        txtDuration.Size = new System.Drawing.Size(260, 23);
        txtDuration.TabIndex = 7;
        BtnSave.Location = new System.Drawing.Point(12, 231);
        BtnSave.Name = "BtnSave";
        BtnSave.Size = new System.Drawing.Size(75, 23);
        BtnSave.TabIndex = 8;
        BtnSave.Text = "Сохранить";
        BtnSave.UseVisualStyleBackColor = true;
        BtnSave.Click += BtnSave_Click;
        BtnCancel.Location = new System.Drawing.Point(93, 231);
        BtnCancel.Name = "BtnCancel";
        BtnCancel.Size = new System.Drawing.Size(75, 23);
        BtnCancel.TabIndex = 9;
        BtnCancel.Text = "Отмена";
        BtnCancel.UseVisualStyleBackColor = true;
        BtnCancel.Click += BtnCancel_Click;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(284, 266);
        Controls.Add(BtnCancel);
        Controls.Add(BtnSave);
        Controls.Add(txtDuration);
        Controls.Add(lblDuration);
        Controls.Add(txtPrice);
        Controls.Add(lblPrice);
        Controls.Add(txtDescription);
        Controls.Add(lblDescription);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Name = "ServiceDetailForm";
        Text = "Детали услуги";
        ResumeLayout(false);
        PerformLayout();
    }
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblDescription;
    private System.Windows.Forms.TextBox txtDescription;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.TextBox txtPrice;
    private System.Windows.Forms.Label lblDuration;
    private System.Windows.Forms.TextBox txtDuration;
    private System.Windows.Forms.Button BtnSave;
    private System.Windows.Forms.Button BtnCancel;
}
