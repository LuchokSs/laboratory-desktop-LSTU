using LaboratoryDataModel.Model;
using LaboratoryDesktop.Model;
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
    /// Логика взаимодействия для MarkAccessDialog.xaml
    /// </summary>
    public partial class MarkAccessDialog : Window
    {
        private Worker _worker;

        public MarkAccessDialog(Worker worker, List<Biomaterial> biomaterials, List<Unit> units, List<Reagent> reagents, int? selectedMaterial = null, AccessTargetType? accessTargetType = null)
        {
            InitializeComponent();

            _worker = worker;

            List<SelectBiomaterialDialog.Row> biomaterialRows = biomaterials.Select(b => new SelectBiomaterialDialog.Row { Content = b, Type = AccessTargetType.Biomaterial }).ToList();
            List<SelectBiomaterialDialog.Row> unitRows = units.Select(u => new SelectBiomaterialDialog.Row { Content = u, Type = AccessTargetType.Unit }).ToList();
            List<SelectBiomaterialDialog.Row> reagentRows = reagents.Select(r => new SelectBiomaterialDialog.Row { Content = r, Type = AccessTargetType.ReagentItem }).ToList();

            cbx_BiomaterialAccess.ItemsSource = biomaterialRows;
            cbx_ReagentItemAccess.ItemsSource = reagentRows;
            cbx_UnitAccess.ItemsSource = unitRows;

            switch (accessTargetType)
            {
                case AccessTargetType.Biomaterial:
                    cbx_BiomaterialAccess.SelectedItem = biomaterialRows.FirstOrDefault(br => ((Biomaterial)br.Content).Id == selectedMaterial) ?? biomaterialRows[0];
                    break;
                case AccessTargetType.Unit:
                    cbx_UnitAccess.SelectedItem = unitRows.FirstOrDefault(br => ((Unit)br.Content).Id == selectedMaterial) ?? unitRows[0];
                    break;
                case AccessTargetType.ReagentItem:
                    cbx_ReagentItemAccess.SelectedItem = reagentRows.FirstOrDefault(br => ((Reagent)br.Content).Id == selectedMaterial) ?? reagentRows[0];
                    break;
                case null:
                    break;
            }
        }

        public Access? Result { get; set; } = null;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Result = new() { Worker = _worker };
            Result.AccessBegin = DateTime.Now;

            if (cbx_UnitAccess.SelectedItem is not null) {
                var unit = ((cbx_UnitAccess.SelectedItem as SelectBiomaterialDialog.Row)!.Content as Unit)!;
                Result.AccessTargets.Add(new AccessTarget() { Name = "Подразделение " + unit.Name, TargetId = unit.Id, TargetType = AccessTargetType.Unit });
            }
            if (cbx_BiomaterialAccess.SelectedItem is not null)
            {
                var biomaterial = ((cbx_BiomaterialAccess.SelectedItem as SelectBiomaterialDialog.Row)!.Content as Biomaterial)!;
                Result.AccessTargets.Add(new AccessTarget() { Name = "Биоматериал " + biomaterial.Id, TargetId = biomaterial.Id, TargetType = AccessTargetType.Biomaterial });
            }
            if (cbx_ReagentItemAccess.SelectedItem is not null)
            {
                var reagent = ((cbx_ReagentItemAccess.SelectedItem as SelectBiomaterialDialog.Row)!.Content as Reagent)!;
                Result.AccessTargets.Add(new AccessTarget() { Name = "Реагент " + reagent.Name, TargetId = reagent.Id, TargetType = AccessTargetType.ReagentItem });
            }

            DialogResult = true;

            Close();
        }
    }
}
