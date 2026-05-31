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
    /// Логика взаимодействия для GenerateReportDialog.xaml
    /// </summary>
    public partial class GenerateReportDialog : Window
    {
        public (DateTime since, DateTime unitl) Result { get => new(DateTime.Parse(dtp_since.Text), DateTime.Parse(dtp_until.Text)); }

        public GenerateReportDialog()
        {
            InitializeComponent();
            dtp_since.Text = DateTime.Today.AddDays(-7).ToString();
            dtp_until.Text = DateTime.Today.ToString();
        }

        private void btn_Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
