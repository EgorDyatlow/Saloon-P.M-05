namespace BeautySalonApp;
partial class ClientsForm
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
        dataGridViewClients = new System.Windows.Forms.DataGridView();
        BtnAdd = new System.Windows.Forms.Button();
        BtnEdit = new System.Windows.Forms.Button();
        BtnDelete = new System.Windows.Forms.Button();
        cmbEntityType = new System.Windows.Forms.ComboBox();
        ((System.ComponentModel.ISupportInitialize)dataGridViewClients).BeginInit();
        SuspendLayout();
        dataGridViewClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewClients.Location = new System.Drawing.Point(12, 12);
        dataGridViewClients.Name = "dataGridViewClients";
        dataGridViewClients.RowTemplate.Height = 25;
        dataGridViewClients.Size = new System.Drawing.Size(660, 400);
        dataGridViewClients.TabIndex = 0;
        BtnAdd.Location = new System.Drawing.Point(12, 418);
        BtnAdd.Name = "BtnAdd";
        BtnAdd.Size = new System.Drawing.Size(75, 23);
        BtnAdd.TabIndex = 1;
        BtnAdd.Text = "Добавить";
        BtnAdd.UseVisualStyleBackColor = true;
        BtnAdd.Click += BtnAdd_Click;
        BtnEdit.Location = new System.Drawing.Point(93, 418);
        BtnEdit.Name = "BtnEdit";
        BtnEdit.Size = new System.Drawing.Size(75, 23);
        BtnEdit.TabIndex = 2;
        BtnEdit.Text = "Изменить";
        BtnEdit.UseVisualStyleBackColor = true;
        BtnEdit.Click += BtnEdit_Click;
        BtnDelete.Location = new System.Drawing.Point(174, 418);
        BtnDelete.Name = "BtnDelete";
        BtnDelete.Size = new System.Drawing.Size(75, 23);
        BtnDelete.TabIndex = 3;
        BtnDelete.Text = "Удалить";
        BtnDelete.UseVisualStyleBackColor = true;
        BtnDelete.Click += BtnDelete_Click;
        cmbEntityType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbEntityType.FormattingEnabled = true;
        cmbEntityType.Location = new System.Drawing.Point(690, 12);
        cmbEntityType.Name = "cmbEntityType";
        cmbEntityType.Size = new System.Drawing.Size(150, 23);
        cmbEntityType.TabIndex = 4;
        cmbEntityType.SelectedIndexChanged += new System.EventHandler(this.cmbEntityType_SelectedIndexChanged);
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(860, 453);
        Controls.Add(cmbEntityType);
        Controls.Add(BtnDelete);
        Controls.Add(BtnEdit);
        Controls.Add(BtnAdd);
        Controls.Add(dataGridViewClients);
        Name = "ClientsForm";
        Text = "Управление клиентами";
        ((System.ComponentModel.ISupportInitialize)dataGridViewClients).EndInit();
        ResumeLayout(false);
    }
    private System.Windows.Forms.DataGridView dataGridViewClients;
    private System.Windows.Forms.Button BtnAdd;
    private System.Windows.Forms.Button BtnEdit;
    private System.Windows.Forms.Button BtnDelete;
    private System.Windows.Forms.ComboBox cmbEntityType;
}
