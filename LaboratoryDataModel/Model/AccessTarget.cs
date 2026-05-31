using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryDataModel.Model
{
    public enum AccessTargetType 
    {
        Biomaterial = 3,
        Unit = 1,
        ReagentItem = 2
    }

    public class AccessTarget
    {
        public AccessTargetType TargetType { get; set; }
        public int TargetId { get; set; }
        public required string Name { get; set; }
    }
}
