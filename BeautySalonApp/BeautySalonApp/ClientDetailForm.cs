using System;
using System.Windows.Forms;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class ClientDetailForm : Form
{
    private Client _client;
    private BeautySalonContext _db;
    private bool _isNew;
    public ClientDetailForm(int? clientId = null)
    {
        InitializeComponent();
        _db = new BeautySalonContext();
        if (clientId.HasValue)
        {
            _client = _db.Clients.Find(clientId.Value);
            _isNew = _client == null;
        }
        else
        {
            _client = null;
            _isNew = true;
        }

        if (!_isNew && _client != null)
        {
            txtFullName.Text = _client.FullName ?? "";
            txtPhone.Text = _client.Phone ?? "";
            txtEmail.Text = _client.Email ?? "";
            txtBirthDate.Text = _client.BirthDate ?? "";
        }
    }
    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Введите ФИО клиента.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            if (_isNew)
            {
                _client = new Client();
            }
            else
            {
                _client = _db.Clients.Find(_client.Id);
            }
            _client.FullName = txtFullName.Text.Trim();
            _client.Phone = txtPhone.Text.Trim();
            _client.Email = txtEmail.Text.Trim();
            _client.BirthDate = txtBirthDate.Text.Trim();
            _client.CreatedAt = _isNew ? DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") : _client.CreatedAt;
            if (_isNew)
            {
                _db.Clients.Add(_client);
            }
            _db.SaveChanges();
            MessageBox.Show("Клиент успешно сохранен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    private void ClientDetailForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _db?.Dispose();
    }
}
