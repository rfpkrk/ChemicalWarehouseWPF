using System;
using System.ComponentModel;
namespace ChemicalWarehouseWPF.Models
{
    public class ReagentModel : INotifyPropertyChanged
    {
        public int ReagentID { get; set; }
        public string ReagentCode { get; set; }
        public string ReagentName { get; set; }
        public string ChemicalFormula { get; set; }
        public string CASNumber { get; set; }
        public string TypeName { get; set; }
        public string HazardClass { get; set; }
        public string UnitSymbol { get; set; }
        public decimal? MinStockLevel { get; set; }
        public decimal? MaxStockLevel { get; set; }
        public string StorageTemperature { get; set; }
        public string StorageConditions { get; set; }

        private bool _isActive;
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}