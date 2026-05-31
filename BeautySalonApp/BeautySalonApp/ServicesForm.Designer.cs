namespace BeautySalonApp;
partial class ServicesForm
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
        dataGridViewServices = new System.Windows.Forms.DataGridView();
        BtnAdd = new System.Windows.Forms.Button();
        BtnEdit = new System.Windows.Forms.Button();
        BtnDelete = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewServices).BeginInit();
        SuspendLayout();
        dataGridViewServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewServices.Location = new System.Drawing.Point(12, 12);
        dataGridViewServices.Name = "dataGridViewServices";
        dataGridViewServices.RowTemplate.Height = 25;
        dataGridViewServices.Size = new System.Drawing.Size(660, 400);
        dataGridViewServices.TabIndex = 0;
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
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(684, 453);
        Controls.Add(BtnDelete);
        Controls.Add(BtnEdit);
        Controls.Add(BtnAdd);
        Controls.Add(dataGridViewServices);
        Name = "ServicesForm";
        Text = "Управление услугами";
        ((System.ComponentModel.ISupportInitialize)dataGridViewServices).EndInit();
        ResumeLayout(false);
    }
    private System.Windows.Forms.DataGridView dataGridViewServices;
    private System.Windows.Forms.Button BtnAdd;
    private System.Windows.Forms.Button BtnEdit;
    private System.Windows.Forms.Button BtnDelete;
}
