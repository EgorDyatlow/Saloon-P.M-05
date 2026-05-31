namespace BeautySalonApp;
partial class MastersForm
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
        dataGridViewMasters = new System.Windows.Forms.DataGridView();
        BtnAdd = new System.Windows.Forms.Button();
        BtnEdit = new System.Windows.Forms.Button();
        BtnDelete = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewMasters).BeginInit();
        SuspendLayout();
        dataGridViewMasters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewMasters.Location = new System.Drawing.Point(12, 12);
        dataGridViewMasters.Name = "dataGridViewMasters";
        dataGridViewMasters.RowTemplate.Height = 25;
        dataGridViewMasters.Size = new System.Drawing.Size(660, 400);
        dataGridViewMasters.TabIndex = 0;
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
        Controls.Add(dataGridViewMasters);
        Name = "MastersForm";
        Text = "Управление мастерами";
        ((System.ComponentModel.ISupportInitialize)dataGridViewMasters).EndInit();
        ResumeLayout(false);
    }
    private System.Windows.Forms.DataGridView dataGridViewMasters;
    private System.Windows.Forms.Button BtnAdd;
    private System.Windows.Forms.Button BtnEdit;
    private System.Windows.Forms.Button BtnDelete;
}
