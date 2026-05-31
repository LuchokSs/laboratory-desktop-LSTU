using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryDataModel.Model
{
    public class RequiredAnalisys
    {
        public int BiomaterialId { get; set; }
        public int AnalysistypeId { get; set; }
        public string? AnalysisResult { get; set; } 
        public int RequiredAnalysisId { get; set; }
    }
}
