using LaboratoryDataModel.Model;
using LaboratoryDataModel.Services;
using Microsoft.Win32;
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

namespace LaboratoryResultViewer
{
    /// <summary>
    /// Логика взаимодействия для AnalysisResultDialog.xaml
    /// </summary>
    public partial class AnalysisResultDialog : Window
    {
        public class RequiredAnalysisRow
        {
            public required string AnalysisType { get; set; }
            public required string? AnalysisResult { get; set; }
            public required int Id { get; set; }
        }

        public AnalysisResultDialog(List<RequiredAnalisys> requiredAnalisys, List<AnalysisType> analysisTypes, Biomaterial biomaterial, Orderer orderer)
        {
            InitializeComponent();

            lbx_Analysis.ItemsSource = requiredAnalisys.Select(ra => new RequiredAnalysisRow
            {
                AnalysisResult = ra.AnalysisResult,
                AnalysisType = analysisTypes.First(at => at.Id == ra.AnalysistypeId).Name,
                Id = ra.RequiredAnalysisId
            });

            _biomaterial = biomaterial;
            _requiredAnalisys = requiredAnalisys;
            _analysisTypes = analysisTypes;
            _orderer = orderer;
        }

        private List<RequiredAnalisys> _requiredAnalisys;
        private List<AnalysisType> _analysisTypes;
        private Biomaterial _biomaterial;
        private Orderer _orderer;

        private void btn_OK_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btn_Load_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new();
            dialog.Filter = "Файлы результата (.pdf)|*.pdf";
            if (dialog.ShowDialog() is not null and true) {
                ReportGenerator generator = new();
                generator.GenerateBiomaterialReport(dialog.FileName, _biomaterial, _orderer, _requiredAnalisys, _analysisTypes);
            }
        }
    }
}
