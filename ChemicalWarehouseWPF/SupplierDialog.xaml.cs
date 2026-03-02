using System;
using System.Windows;
using ChemicalWarehouseWPF.Models;
namespace ChemicalWarehouseWPF.Views
{
    public partial class SupplierDialog : Window
    {
        private ChemicalWarehouseDBEntities3 _context;
        private Suppliers _supplier;
        private bool _isEditMode;

        public SupplierDialog(ChemicalWarehouseDBEntities3 context, Suppliers supplier = null)
        {
            InitializeComponent();
            _context = context;
            _isEditMode = supplier != null;
            _supplier = supplier ?? new Suppliers();

            if (_isEditMode)
                LoadSupplierData();

            Title = _isEditMode ? "Редактирование поставщика" : "Добавление поставщика";
        }
        private void LoadSupplierData()
        {
            txtSupplierName.Text = _supplier.SupplierName;
            txtContactPerson.Text = _supplier.ContactPerson;
            txtPhone.Text = _supplier.PhoneNumber;
            txtEmail.Text = _supplier.Email;
            txtINN.Text = _supplier.INN;
            txtKPP.Text = _supplier.KPP;
            txtAddress.Text = _supplier.Address;
            chkIsActive.IsChecked = _supplier.IsActive;
        }
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Введите наименование поставщика", "Ошибка");
                txtSupplierName.Focus();
                return false;
            }
            return true;
        }
        private void SaveSupplier()
        {
            try
            {
                _supplier.SupplierName = txtSupplierName.Text.Trim();
                _supplier.ContactPerson = txtContactPerson.Text?.Trim();
                _supplier.PhoneNumber = txtPhone.Text?.Trim();
                _supplier.Email = txtEmail.Text?.Trim();
                _supplier.INN = txtINN.Text?.Trim();
                _supplier.KPP = txtKPP.Text?.Trim();
                _supplier.Address = txtAddress.Text?.Trim();
                _supplier.IsActive = chkIsActive.IsChecked ?? true;

                if (!_isEditMode)
                {
                    _context.Suppliers.Add(_supplier);
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateFields())
                SaveSupplier();
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}