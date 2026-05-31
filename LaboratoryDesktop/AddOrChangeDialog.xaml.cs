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

namespace LaboratoryDesktop
{
    /// <summary>
    /// Логика взаимодействия для AddOrChangeDialog.xaml
    /// </summary>
    public partial class AddOrChangeDialog : Window
    {
        public ReagentItem Result { get; set; }

        private List<Reagent> _reagents;
        private List<Custom> _customs;

        public AddOrChangeDialog(List<Custom> customs, List<Reagent> reagents, ReagentItem item)
        {
            InitializeComponent();

            Result = item;
            _customs = customs;
            _reagents = reagents;

            cbx_Custom.ItemsSource = _customs;
            cbx_Custom.SelectedIndex = _customs.FindIndex(i => i.Id == item.Custom?.Id);

            cbx_Reagent.ItemsSource = _reagents;
            cbx_Reagent.SelectedIndex = _reagents.FindIndex(i => i.Id == item.Reagent?.Id);
        }

        private void btn_Save_Click(object sender, RoutedEventArgs e)
        {
            if (Result is null) Result = new();

            Result.Reagent = (Reagent)cbx_Reagent.SelectedItem;
            Result.Custom = (Custom)cbx_Custom.SelectedItem;

            DialogResult = true;
            Close();
        }

        private void btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
