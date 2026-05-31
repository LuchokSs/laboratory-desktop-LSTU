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
    /// Логика взаимодействия для AuthorizeDialog.xaml
    /// </summary>
    public partial class AuthorizeDialog : Window
    {
        public string Phone { get; set; }
        public string Name { get; set; }

        public AuthorizeDialog()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Phone = tbx_Phone.Text;
            Name = tbx_Name.Text;

            DialogResult = true;
            Close();
        }
    }
}
