using System;

namespace ChemicalWarehouseWPF.Models
{
    public class ReagentViewModel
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
        public bool IsActive { get; set; }
    }
}