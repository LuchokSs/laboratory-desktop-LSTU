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

namespace LaboratoryResultViewer
{
    /// <summary>
    /// Логика взаимодействия для CreateOrderDialog.xaml
    /// </summary>
    public partial class CreateOrderDialog : Window
    {
        private readonly int _ordererId;

        public Biomaterial CreatedBiomaterial { get; private set; }
        public List<RequiredAnalisys> CreatedAnalyses { get; private set; }

        public CreateOrderDialog(int ordererId, List<AnalysisType> analysisTypes)
        {
            InitializeComponent();
            
            _ordererId = ordererId;
            AnalysisTypesListBox.ItemsSource = analysisTypes;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (AnalysisTypesListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы один вид анализа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CreatedBiomaterial = new Biomaterial
            {
                OrderDate = DateTime.Now,
                OrderereId = _ordererId,
                Status = "Создан"
            };

            CreatedAnalyses = new List<RequiredAnalisys>();

            foreach (AnalysisType selectedAnalysis in AnalysisTypesListBox.SelectedItems)
            {
                CreatedAnalyses.Add(new RequiredAnalisys
                {
                    AnalysistypeId = selectedAnalysis.Id
                });
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
