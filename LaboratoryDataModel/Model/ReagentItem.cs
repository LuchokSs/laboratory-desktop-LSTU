using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryDesktop.Model
{
    public class ReagentItem
    {
        public int Id { get; set; }
        public Custom Custom { get; set; }
        public string CustomString { get => Custom.PurchaseDateString + " " + Custom.Supplier; }
        public Reagent Reagent { get; set; }
        public string ReagentString { get => Reagent.Name; }
    }
}
