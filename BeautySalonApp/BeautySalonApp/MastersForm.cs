using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BeautySalonApp.Data;
using BeautySalonApp.Models;
namespace BeautySalonApp;
    public partial class MastersForm : Form
    {
    private BeautySalonContext _db;
    private readonly BeautySalonApp.Models.User _currentUser;
    public MastersForm(BeautySalonApp.Models.User currentUser = null)
    {
        _currentUser = currentUser;
        InitializeComponent();
        _db = new BeautySalonContext();
        ApplyRoleRestrictions();
        LoadMasters();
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
    private void LoadMasters()
    {
        try
        {
            var masters = _db.Masters.ToList();
            dataGridViewMasters.DataSource = masters;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке мастеров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        MasterDetailForm detailForm = new MasterDetailForm(null);
        if (detailForm.ShowDialog() == DialogResult.OK)
        {
            LoadMasters();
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
        if (dataGridViewMasters.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите мастера для редактирования.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var selectedMaster = dataGridViewMasters.SelectedRows[0].DataBoundItem as Master;
        MasterDetailForm detailForm = new MasterDetailForm(selectedMaster?.Id);
        if (detailForm.ShowDialog() == DialogResult.OK)
        {
            LoadMasters();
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
        if (dataGridViewMasters.SelectedRows.Count == 0)
        {
            MessageBox.Show("Выберите мастера для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (MessageBox.Show("Вы уверены, что хотите удалить этого мастера?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try
            {
                var selectedMaster = dataGridViewMasters.SelectedRows[0].DataBoundItem as Master;
                var masterToDelete = _db.Masters.FirstOrDefault(m => m.Id == selectedMaster.Id);
                if (masterToDelete != null)
                {
                    _db.Masters.Remove(masterToDelete);
                    _db.SaveChanges();
                    LoadMasters();
                    MessageBox.Show("Мастер успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении мастера: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    private void MastersForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        _db?.Dispose();
    }
}
