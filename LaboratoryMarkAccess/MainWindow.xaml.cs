using LaboratoryDataModel.Model;
using LaboratoryDesktop;
using LaboratoryDesktop.Model;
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

namespace LaboratoryMarkAccess;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Worker _worker;
    private AccessTargetType _type;
    private int _accessTargetid = -1;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void updateAccess_Click(object sender, RoutedEventArgs e)
    {
        MarkAccessDialog dialog = new(_worker,
            DBManager.GetAllActiveBiomaterials(),
            DBManager.GetUnits(_worker.AccessLevel),
            DBManager.GetAvailableReagents(),
            _accessTargetid, _type);

        if (dialog.ShowDialog() is not null and true)
        {
            DBManager.MarkAccess(dialog.Result);
        }

        UpdateList();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        AuthorizeDialog dialog = new();
        this.Hide();
        dialog.ShowDialog();

        if (string.IsNullOrEmpty(dialog.Name))
        {
            Close();
        }
        this.Show();

        _worker = DBManager.GetWorker(dialog.Name);
        tbk_AccountName.Text = _worker.WorkerName;

        chooseMaterial_Click(null!, null!);
    }

    private void UpdateList()
    {
        _acceses = [.. DBManager.GetAccesses(_worker, _type, _accessTargetid)];

        lbx_Customs.ItemsSource = _acceses;
    }

    private ObservableCollection<Access> _acceses = [];

    private void chooseMaterial_Click(object sender, RoutedEventArgs e)
    {
        SelectBiomaterialDialog dialog = new(DBManager.GetAllActiveBiomaterials(), DBManager.GetUnits(_worker.AccessLevel), DBManager.GetAvailableReagents());
        if (dialog.ShowDialog() is not null and true)
        {
            _type = dialog.Result!.Type;
            switch (dialog.Result!.Type)
            {
                case AccessTargetType.Biomaterial:
                    _accessTargetid = ((Biomaterial)dialog.Result.Content).Id;
                    break;
                case AccessTargetType.Unit:
                    _accessTargetid = ((Unit)dialog.Result.Content).Id;
                    break;
                case AccessTargetType.ReagentItem:
                    _accessTargetid = ((Reagent)dialog.Result.Content).Id;
                    break;
            }

            UpdateList();

            tbk_SelectedMaterial.Text = dialog.Result!.Info;
        }
        else
        {
            UpdateList();
            return;
        }
    }

    private void completeAccess_Click(object sender, RoutedEventArgs e)
    {
        Access? access = ((Button)sender).Tag as Access;
        if (access is null) return;

        var result = MessageBox.Show("Вы уверены, что хотите отметить завершение доступа?", "Вы уверены?", MessageBoxButton.YesNo);
        if (result == MessageBoxResult.Yes)
        {
            if (access.AccessTargets.FirstOrDefault(at => at.TargetType == AccessTargetType.Biomaterial) is not null and var accessTarget)
            {
                Biomaterial biomaterial;
                MarkBiomaterialStateDialog dialog = new(biomaterial = DBManager.GetBiomaterialById(accessTarget.TargetId));

                if (dialog.ShowDialog() is not null and true)
                {
                    DBManager.UpdateBiomaterialStatus(biomaterial.Id, dialog.Result, dialog.IsComplete);

                    if (dialog.RequiredAnalisys is not null) 
                    {
                        DBManager.UpdateRequiredAnalysis(dialog.RequiredAnalisys);
                    }
                }
            }

            DBManager.CompleteAccess(access);
        }

        UpdateList();
    }
}