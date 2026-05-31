using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace LaboratoryDesktop.Model
{
    public class Custom
    {
        public int Id { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Today;
        
        public string PurchaseDateString 
        { 
            get => PurchaseDate.ToString("dd.MM.yyyy"); 
            set => PurchaseDate = DateTime.Parse(value); 
        }

        public string Supplier { get; set; } = "Поставщик";
        
        public float Amount { get; set; }
        public string AmountString 
        { 
            get => Amount.ToString(); 
            set => Amount = float.Parse(value); 
        }

        public string AsString { get => PurchaseDateString + " " + Supplier; }
    }
}
