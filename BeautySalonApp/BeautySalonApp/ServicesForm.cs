using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
public partial class ServicesForm : Form
{
    private BeautySalonContext _db;
    private readonly BeautySalonApp.Models.User _currentUser;
    public ServicesForm(BeautySalonApp.Models.User currentUser = null)
    {
        _currentUser = currentUser;
        InitializeComponent();
        _db = new BeautySalonContext();
        ApplyRoleRestrictions();
        LoadServices();
    }
    private void ApplyRoleRestrictions()
    {
        try
        {
            if (_currentUser == null) return;
            var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
            if (rn == "client" || rn.Contains("client"))
            {
                BtnAdd.Enabled = false;
                BtnEdit.Enabled = false;
                BtnDelete.Enabled = false;
            }
        }
        catch { }
    }
    private void LoadServices()
    {
        try
        {
            var services = _db.Services.ToList();
            dataGridViewServices.DataSource = services;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void BtnAdd_Click(object sender, EventArgs e)
    {
        if (_currentUser != null)
        {
            var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
            if (rn == "client" || rn.Contains("client"))
            {
                MessageBox.Show("У вас нет прав для добавления.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        ServiceDetailForm detailForm = new ServiceDetailForm(null);
        if (detailForm.ShowDialog() == DialogResult.OK)
        {
            LoadServices();
        }
    }
    private void BtnEdit_Click(object sender, EventArgs e)
    {
        if (_currentUser != null)
        {
            var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
            if (rn == "client" || rn.Contains("client"))
            {
                MessageBox.Show("У вас нет прав для редактирования.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        if (dataGridViewServices.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите услугу для редактирования.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var selectedService = dataGridViewServices.SelectedRows[0].DataBoundItem as Service;
        ServiceDetailForm detailForm = new ServiceDetailForm(selectedService?.Id);
        if (detailForm.ShowDialog() == DialogResult.OK)
        {
            LoadServices();
        }
    }
    private void BtnDelete_Click(object sender, EventArgs e)
    {
        if (_currentUser != null)
        {
            var rn = _currentUser.Role?.Name?.ToLower() ?? string.Empty;
            if (rn == "client" || rn.Contains("client"))
            {
                MessageBox.Show("У вас нет прав для удаления.", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        if (dataGridViewServices.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите услугу для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Вы уверены, что хотите удалить эту услугу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try
            {
                var selectedService = dataGridViewServices.SelectedRows[0].DataBoundItem as Service;
                var serviceToDelete = _db.Services.FirstOrDefault(s => s.Id == selectedService.Id);
                if (serviceToDelete != null)
                {
                    _db.Services.Remove(serviceToDelete);
                    _db.SaveChanges();
                    LoadServices();
                    MessageBox.Show("Услуга успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении услуги: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    private void ServicesForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _db?.Dispose();
    }
}
