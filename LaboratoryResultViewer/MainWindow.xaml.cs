using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LaboratoryDataModel.Model;
using LaboratoryDesktop;

namespace LaboratoryResultViewer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    ObservableCollection<Biomaterial> _biomaterials = [];

    private void btn_Receive_Click(object sender, RoutedEventArgs e)
    {
        Biomaterial? biomaterial = ((Button)sender).Tag as Biomaterial;
        if (biomaterial is null) return;

        DBManager.ReceieveBiomaterial(biomaterial.Id);

        _biomaterials = [.. DBManager.GetAllBiomaterials(_orderer.Id)];

        lbx_Customs.ItemsSource = _biomaterials;
    }

    private void btn_Cancel_Click(object sender, RoutedEventArgs e)
    {
        Biomaterial? biomaterial = ((Button)sender).Tag as Biomaterial;
        if (biomaterial is null) return;

        DBManager.CancelBiomaterial(biomaterial.Id);

        _biomaterials = [.. DBManager.GetAllBiomaterials(_orderer.Id)];

        lbx_Customs.ItemsSource = _biomaterials;
    }

    private Orderer _orderer;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        AuthorizeDialog dialog = new();
        this.Hide();
        dialog.ShowDialog();

        if (string.IsNullOrEmpty(dialog.Phone) || string.IsNullOrEmpty(dialog.Name))
        {
            Close();
        }
        this.Show();

        Orderer orderer = DBManager.GetOrCreateOrderer(dialog.Phone, dialog.Name);

        _orderer = orderer;
        _biomaterials = [..DBManager.GetAllBiomaterials(orderer.Id)];

        tbk_AccountName.Text = orderer.Name;

        lbx_Customs.ItemsSource = _biomaterials;
    }

    private void btn_CreateOrder_Click(object sender, RoutedEventArgs e)
    {
        CreateOrderDialog dialog = new(_orderer.Id, DBManager.GetAnalysisTypes());

        if (dialog.ShowDialog() is not null and true)
        {
            DBManager.CreateBiomaterial(dialog.CreatedBiomaterial, dialog.CreatedAnalyses);
        }

        _biomaterials = [.. DBManager.GetAllBiomaterials(_orderer.Id)];

        lbx_Customs.ItemsSource = _biomaterials;
    }

    private void btn_ViewResult_Click(object sender, RoutedEventArgs e)
    {
        Biomaterial? biomaterial = ((Button)sender).Tag as Biomaterial;
        if (biomaterial is null) return;

        AnalysisResultDialog dialog = new(DBManager.GetRequredAnalysis(biomaterial.Id), DBManager.GetAnalysisTypes(), biomaterial, _orderer);

        dialog.ShowDialog();
    }
}