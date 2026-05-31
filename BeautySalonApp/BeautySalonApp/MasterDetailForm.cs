using System;
using System.Windows.Forms;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class MasterDetailForm : Form
{
    private Master _master;
    private BeautySalonContext _db;
    private bool _isNew;
    public MasterDetailForm(int? masterId = null)
    {
        InitializeComponent();
        _db = new BeautySalonContext();
        if (masterId.HasValue)
        {
            _master = _db.Masters.Find(masterId.Value);
            _isNew = _master == null;
        }
        else
        {
            _master = null;
            _isNew = true;
        }
        if (!_isNew && _master != null)
        {
            txtFullName.Text = _master.FullName ?? "";
            txtSpecialty.Text = _master.Speciality ?? "";
            txtPhone.Text = _master.Phone ?? "";
            txtHireDate.Text = _master.HireDate ?? "";
        }
    }
    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Введите ФИО мастера.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            if (_isNew)
            {
                _master = new Master();
            }
            else
            {
                _master = _db.Masters.Find(_master.Id);
            }
            _master.FullName = txtFullName.Text.Trim();
            _master.Speciality = txtSpecialty.Text.Trim();
            _master.Phone = txtPhone.Text.Trim();
            _master.HireDate = txtHireDate.Text.Trim();
            if (_isNew)
            {
                _db.Masters.Add(_master);
            }
            _db.SaveChanges();
            MessageBox.Show("Мастер успешно сохранен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void BtnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        this.Close();
    }
    private void MasterDetailForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _db?.Dispose();
    }
}
