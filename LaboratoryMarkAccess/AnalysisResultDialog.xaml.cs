using LaboratoryDataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LaboratoryMarkAccess
{
    /// <summary>
    /// Логика взаимодействия для AnalysisResultDialog.xaml
    /// </summary>
    public partial class AnalysisResultDialog : Window
    {
        public class RequiredAnalysisRow
        {
            public required string AnalysisType { get; set; }
            public required string AnalysisResult { get; set; }
            public required int Id { get; set; }
        }

        public AnalysisResultDialog(List<RequiredAnalisys> requiredAnalisys, List<AnalysisType> analysisTypes)
        {
            InitializeComponent();

            lbx_Analysis.ItemsSource = requiredAnalisys.Select(ra => new RequiredAnalysisRow
            {
                AnalysisResult = ra.AnalysisResult,
                AnalysisType = analysisTypes.First(at => at.Id == ra.AnalysistypeId).Name,
                Id = ra.RequiredAnalysisId
            });
        }

        public List<RequiredAnalisys> Result { get; set; }

        private void btn_OK_Click(object sender, RoutedEventArgs e)
        {
            Result = lbx_Analysis
                .Items
                .OfType<RequiredAnalysisRow>()
                .Select(rar => new RequiredAnalisys { RequiredAnalysisId = rar.Id, AnalysisResult = rar.AnalysisResult })
                .ToList();

            DialogResult = true;
            Close();
        }

        private void btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
