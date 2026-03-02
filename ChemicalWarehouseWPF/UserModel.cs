using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ChemicalWarehouseWPF.Models
{
    public class UserModel
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string RoleName { get; set; }
        public string DepartmentName { get; set; }
        public string FullName
        {
            get
            {
                if (string.IsNullOrEmpty(MiddleName))
                    return $"{LastName} {FirstName}";
                return $"{LastName} {FirstName} {MiddleName}";
            }
        }
        public string ShortName
        {
            get
            {
                if (string.IsNullOrEmpty(MiddleName))
                    return $"{LastName} {FirstName[0]}.";
                return $"{LastName} {FirstName[0]}.{MiddleName[0]}.";
            }
        }
    }
}
