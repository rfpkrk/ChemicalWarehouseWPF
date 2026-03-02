using System;
using System.Linq;
using System.Windows;
using ChemicalWarehouseWPF.Models;

namespace ChemicalWarehouseWPF.Views
{
    public partial class BatchDialog : Window
    {
        private ChemicalWarehouseDBEntities3 _db;
        private ReagentBatches _batch;
        private bool _edit;
        public BatchDialog(ChemicalWarehouseDBEntities3 db, ReagentBatches batch = null)
        {
            InitializeComponent();
            _db = db; _edit = batch != null; _batch = batch ?? new ReagentBatches();
            LoadBoxes(); if (_edit) LoadData();
            Title = _edit ? "Ред. партии" : "Новая партия";
        }
        void LoadBoxes()
        {
            cmbReagent.ItemsSource = _db.Reagents.Where(r => r.IsActive == true).ToList();
            cmbSupplier.ItemsSource = _db.Suppliers.Where(s => s.IsActive == true).ToList();
            cmbLocation.ItemsSource = _db.StorageLocations.Where(l => l.IsOccupied == false).ToList();
            if (_edit && _batch.LocationID != null)
            {
                var locs = _db.StorageLocations.ToList();
                if (!locs.Any(l => l.LocationID == _batch.LocationID))
                { var cur = _db.StorageLocations.Find(_batch.LocationID); if (cur != null) locs.Add(cur); }
                cmbLocation.ItemsSource = locs.OrderBy(l => l.LocationCode);
            }
        }
        void LoadData()
        {
            txtBatchNumber.Text = _batch.BatchNumber;
            cmbReagent.SelectedValue = _batch.ReagentID;
            cmbSupplier.SelectedValue = _batch.SupplierID;
            dpArrivalDate.SelectedDate = _batch.ArrivalDate;
            dpExpirationDate.SelectedDate = _batch.ExpirationDate;
            txtQuantity.Text = _batch.CurrentQuantity.ToString();
            cmbLocation.SelectedValue = _batch.LocationID;
            txtManufacturer.Text = _batch.Manufacturer;
            txtCertificate.Text = _batch.CertificateNumber;
            txtNotes.Text = _batch.Notes;
        }
        bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtBatchNumber.Text)) { MessageBox.Show("Введите номер"); txtBatchNumber.Focus(); return false; }
            if (cmbReagent.SelectedValue == null) { MessageBox.Show("Выберите реагент"); return false; }
            if (cmbSupplier.SelectedValue == null) { MessageBox.Show("Выберите поставщика"); return false; }
            if (dpArrivalDate.SelectedDate == null) { MessageBox.Show("Выберите дату"); return false; }
            if (dpExpirationDate.SelectedDate == null) { MessageBox.Show("Выберите срок"); return false; }
            if (string.IsNullOrWhiteSpace(txtQuantity.Text) || !decimal.TryParse(txtQuantity.Text, out decimal q) || q <= 0)
            { MessageBox.Show("Введите корректное количество"); txtQuantity.Focus(); return false; }
            if (cmbLocation.SelectedValue == null) { MessageBox.Show("Выберите место"); return false; }
            return true;
        }
        void Save()
        {
            try
            {
                _batch.BatchNumber = txtBatchNumber.Text.Trim();
                _batch.ReagentID = (int)cmbReagent.SelectedValue;
                _batch.SupplierID = (int)cmbSupplier.SelectedValue;
                _batch.ArrivalDate = dpArrivalDate.SelectedDate.Value;
                _batch.ExpirationDate = dpExpirationDate.SelectedDate.Value;
                _batch.CurrentQuantity = decimal.Parse(txtQuantity.Text);
                _batch.InitialQuantity = _edit ? _batch.InitialQuantity : _batch.CurrentQuantity;
                _batch.LocationID = (int)cmbLocation.SelectedValue;
                _batch.Manufacturer = txtManufacturer.Text?.Trim();
                _batch.CertificateNumber = txtCertificate.Text?.Trim();
                _batch.Notes = txtNotes.Text?.Trim();
                _batch.IsAvailable = true;
                if (!_edit)
                {
                    _db.ReagentBatches.Add(_batch);
                    var loc = _db.StorageLocations.Find(_batch.LocationID);
                    if (loc != null) loc.IsOccupied = true;
                }
                _db.SaveChanges();
                DialogResult = true; Close();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
        void BtnSave_Click(object s, RoutedEventArgs e) { if (Validate()) Save(); }
        void BtnCancel_Click(object s, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}