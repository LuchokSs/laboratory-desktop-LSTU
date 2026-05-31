using LaboratoryDataModel.Model;
using LaboratoryDesktop;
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
    /// Логика взаимодействия для MarkBiomaterialStateDialog.xaml
    /// </summary>
    public partial class MarkBiomaterialStateDialog : Window
    {
        public MarkBiomaterialStateDialog(Biomaterial biomaterial)
        {
            InitializeComponent();

            tbk_OldDescription.Text = biomaterial.Status;
            tbx_NewDescription.Text = biomaterial.Status;

            _biomaterial = biomaterial;
        }

        private void btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private Biomaterial _biomaterial;

        public string Result { get => tbx_NewDescription.Text; }
        public bool IsComplete { get => cbx_Complete.IsChecked is not null and true; }
        public List<RequiredAnalisys>? RequiredAnalisys { get; set; } = null;

        private void btn_Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void btn_AnalysisResult_Click(object sender, RoutedEventArgs e)
        {
            AnalysisResultDialog dialog = new(DBManager.GetRequredAnalysis(_biomaterial.Id), DBManager.GetAnalysisTypes());

            if (dialog.ShowDialog() is not null and true)
            {
                RequiredAnalisys = dialog.Result;
            }
        }
    }
}
