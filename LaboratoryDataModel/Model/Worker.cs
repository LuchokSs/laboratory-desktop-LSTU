using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryDataModel.Model
{
    public class Worker
    {
        public int WorkerId { get; set; }
        public required string WorkerName { get; set; }
        public int AccessLevel { get; set; } = 0;
    }
}
