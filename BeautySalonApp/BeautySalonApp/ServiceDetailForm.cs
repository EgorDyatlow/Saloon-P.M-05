using System;
using System.Windows.Forms;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class ServiceDetailForm : Form
{
    private Service _service;
    private BeautySalonContext _db;
    private bool _isNew;
    public ServiceDetailForm(int? serviceId = null)
    {
        InitializeComponent();
        _db = new BeautySalonContext();
        if (serviceId.HasValue)
        {
            _service = _db.Services.Find(serviceId.Value);
            _isNew = _service == null;
        }
        else
        {
            _service = null;
            _isNew = true;
        }
        if (!_isNew && _service != null)
        {
            txtName.Text = _service.Name ?? "";
            txtDescription.Text = _service.Description ?? "";
            txtPrice.Text = _service.Price.ToString();
            txtDuration.Text = _service.DurationMin.ToString();
        }
    }
    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Введите название услуги.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("Введите корректную цену.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtDuration.Text, out int duration))
        {
            MessageBox.Show("Введите корректную длительность в минутах.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_isNew)
            {
                _service = new Service();
            }
            else
            {
                _service = _db.Services.Find(_service.Id);
            }
            _service.Name = txtName.Text.Trim();
            _service.Description = txtDescription.Text.Trim();
            _service.Price = price;
            _service.DurationMin = duration;
            if (_isNew)
            {
                _db.Services.Add(_service);
            }
            _db.SaveChanges();
            MessageBox.Show("Услуга успешно сохранена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    private void ServiceDetailForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _db?.Dispose();
    }
}
