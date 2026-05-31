using LaboratoryDataModel.Model;
using LaboratoryDesktop.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для SelectBiomaterialDialog.xaml
    /// </summary>
    public partial class SelectBiomaterialDialog : Window
    {
        public class Row
        {
            public string Info {
                get
                {
                    return Type switch
                    {
                        AccessTargetType.Biomaterial => "Биоматериал " + ((Biomaterial)Content).Id,
                        AccessTargetType.Unit => "Подразделение " + ((Unit)Content).Name,
                        AccessTargetType.ReagentItem => "Реагент " + ((Reagent)Content).Name,
                        _ => "Неизвестно"
                    };
                }
            }
            public required object Content { get; set; }
            public AccessTargetType Type { get; set; }
        }

        public Row? Result { get; set; } = null;

        public SelectBiomaterialDialog(List<Biomaterial> biomaterials, List<Unit> units, List<Reagent> reagents)
        {
            InitializeComponent();

            List<Row> rows = [];
            rows.AddRange(biomaterials.Select(el => new Row { Content = el, Type = AccessTargetType.Biomaterial }));
            rows.AddRange(units.Select(el => new Row { Content = el, Type = AccessTargetType.Unit }));
            rows.AddRange(reagents.Select(el => new Row { Content = el, Type = AccessTargetType.ReagentItem }));

            AnalysisTypesListBox.ItemsSource = rows;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Result = (Row)AnalysisTypesListBox.SelectedItem;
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
