using System;
using System.Linq;
using System.Windows;
using ChemicalWarehouseWPF.Models;
namespace ChemicalWarehouseWPF.Views
{
    public partial class ReagentDialog : Window
    {
        private ChemicalWarehouseDBEntities3 _context;
        private Reagents _reagent;
        private bool _isEditMode;
        public ReagentDialog(ChemicalWarehouseDBEntities3 context, Reagents reagent = null)
        {
            InitializeComponent();
            _context = context;
            _isEditMode = reagent != null;
            _reagent = reagent ?? new Reagents();

            LoadComboBoxes();

            if (_isEditMode)
                LoadReagentData();

            Title = _isEditMode ? "Редактирование реагента" : "Добавление реагента";
        }
        private void LoadComboBoxes()
        {
            try
            {
                cmbType.ItemsSource = _context.ReagentTypes.ToList();
                cmbHazardClass.ItemsSource = _context.HazardClasses.ToList();
                cmbUnit.ItemsSource = _context.UnitsOfMeasure.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }
        private void LoadReagentData()
        {
            txtReagentCode.Text = _reagent.ReagentCode;
            txtReagentName.Text = _reagent.ReagentName;
            txtChemicalFormula.Text = _reagent.ChemicalFormula;
            txtCASNumber.Text = _reagent.CASNumber;
            cmbType.SelectedValue = _reagent.TypeID;
            cmbHazardClass.SelectedValue = _reagent.HazardClassID;
            cmbUnit.SelectedValue = _reagent.UnitID;
            txtMinStock.Text = _reagent.MinStockLevel?.ToString();
            txtMaxStock.Text = _reagent.MaxStockLevel?.ToString();
            txtStorageTemperature.Text = _reagent.StorageTemperature;
            txtStorageConditions.Text = _reagent.StorageConditions;
            chkIsActive.IsChecked = _reagent.IsActive;
        }
        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtReagentCode.Text) ||
                string.IsNullOrWhiteSpace(txtReagentName.Text) ||
                cmbType.SelectedValue == null ||
                cmbUnit.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля", "Ошибка");
                return false;
            }
            return true;
        }
        private void SaveReagent()
        {
            try
            {
                _reagent.ReagentCode = txtReagentCode.Text.Trim();
                _reagent.ReagentName = txtReagentName.Text.Trim();
                _reagent.ChemicalFormula = txtChemicalFormula.Text?.Trim();
                _reagent.CASNumber = txtCASNumber.Text?.Trim();
                _reagent.TypeID = (int)cmbType.SelectedValue;
                _reagent.HazardClassID = cmbHazardClass.SelectedValue as int?;
                _reagent.UnitID = (int)cmbUnit.SelectedValue;

                if (decimal.TryParse(txtMinStock.Text, out decimal min)) _reagent.MinStockLevel = min;
                if (decimal.TryParse(txtMaxStock.Text, out decimal max)) _reagent.MaxStockLevel = max;

                _reagent.StorageTemperature = txtStorageTemperature.Text?.Trim();
                _reagent.StorageConditions = txtStorageConditions.Text?.Trim();
                _reagent.IsActive = chkIsActive.IsChecked ?? true;

                if (!_isEditMode)
                {
                    _reagent.CreatedDate = DateTime.Now;
                    _context.Reagents.Add(_reagent);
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
                SaveReagent();
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}