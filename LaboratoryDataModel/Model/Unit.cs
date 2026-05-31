using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryDataModel.Model
{
    public class Unit
    {
        public int RequiredAccessLevel { get; set; } = 0;

        public required string Name { get; set; } 

        public int Id { get; set; }
    }
}
