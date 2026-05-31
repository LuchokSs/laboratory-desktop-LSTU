using GalaSoft.MvvmLight.CommandWpf;
using LaboratoryDataModel.Model;
using LaboratoryDataModel.Services;
using LaboratoryDesktop.Model;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LaboratoryDesktop;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        //_reagents = new ObservableCollection<Reagent>
        //{
        //    new Reagent
        //    {
        //        Id = 1, Name = "11"
        //    },
        //    new Reagent
        //    {
        //        Id = 2, Name = "22"
        //    },
        //    new Reagent
        //    {
        //        Id = 3, Name = "33"
        //    },
        //    new Reagent
        //    {
        //        Id = 4, Name = "44"
        //    },            
        //    new Reagent
        //    {
        //        Id = 5, Name = "55"
        //    },            
        //    new Reagent
        //    {
        //        Id = 6, Name = "66"
        //    },            
        //    new Reagent
        //    {
        //        Id = 7, Name = "77"
        //    }
        //};

        //_customs = new ObservableCollection<Custom>
        //{
        //    new Custom
        //    {
        //        Id = 1,
        //        PurchaseDate = new DateTime(2024, 1, 15),
        //        Supplier = "ООО 'Ромашка'",
        //        Amount = 125000.50f
        //    },
        //    new Custom
        //    {
        //        Id = 2,
        //        PurchaseDate = new DateTime(2024, 1, 18),
        //        Supplier = "ИП Иванов И.И.",
        //        Amount = 75320.00f
        //    },
        //    new Custom
        //    {
        //        Id = 3,
        //        PurchaseDate = new DateTime(2024, 1, 15),
        //        Supplier = "ООО 'Ромашка'",
        //        Amount = 125000.50f
        //    },
        //    new Custom
        //    {
        //        Id = 4,
        //        PurchaseDate = new DateTime(2024, 1, 18),
        //        Supplier = "ИП Иванов И.И.",
        //        Amount = 75320.00f
        //    },
        //    new Custom
        //    {
        //        Id = 5,
        //        PurchaseDate = new DateTime(2024, 1, 15),
        //        Supplier = "ООО 'Ромашка'",
        //        Amount = 125000.50f
        //    },
        //    new Custom
        //    {
        //        Id = 6,
        //        PurchaseDate = new DateTime(2024, 1, 18),
        //        Supplier = "ИП Иванов И.И.",
        //        Amount = 75320.00f
        //    },
        //    new Custom
        //    {
        //        Id = 7,
        //        PurchaseDate = new DateTime(2024, 1, 15),
        //        Supplier = "ООО 'Ромашка'",
        //        Amount = 125000.50f
        //    },
        //    new Custom
        //    {
        //        Id = 8,
        //        PurchaseDate = new DateTime(2024, 1, 18),
        //        Supplier = "ИП Иванов И.И.",
        //        Amount = 75320.00f
        //    },
        //};

        //_reagentItems = new ObservableCollection<ReagentItem>();
        //Random rand = new Random();
        //int id = 1;
        //foreach (var custom in _customs)
        //{
        //    foreach (var reagent in _reagents)
        //    {
        //        if (rand.Next() % 2 == 0)
        //        {
        //            _reagentItems.Add(new ReagentItem()
        //            {
        //                Id = id,
        //                Custom = custom,
        //                Reagent = reagent
        //            });

        //            id++;
        //        }
        //    }
        //}

        LoadAllData();
    }

    private void LoadAllData()
    {
        DBManager.TestConnection();

        _customs = new ObservableCollection<Custom>(DBManager.GetCustoms());
        _reagentItems = new ObservableCollection<ReagentItem>(DBManager.GetReagentItems());
        _reagents = new ObservableCollection<Reagent>(DBManager.GetReagents());

        PaginationCustomsTotal = _customs.Count;
        PaginationReagentItemsTotal = _reagentItems.Count;
        PaginationReagentsTotal = _reagents.Count;
    }

    private const int paginationCount = 5;

    #region Пагинация Customs
    private ObservableCollection<Custom> _customs;
    private void LoadCustomsData()
    {
        var items = _customs
            .Where(i => string.IsNullOrEmpty(tbx_FilterCustoms.Text) || i.Id.ToString().Contains(tbx_FilterCustoms.Text) || i.Supplier.Contains(tbx_FilterCustoms.Text));
        PaginationCustomsTotal = items.Count();
        items = items.Take(new Range(_paginationCustoms.current * paginationCount, (_paginationCustoms.current + 1) * paginationCount));
        lbx_Customs.ItemsSource = items;
    }


    private (int total, int current) _paginationCustoms = (0, 0);

    private int PaginationCustomsTotal
    {
        set
        {
            if (_paginationCustoms.total == value / paginationCount) return;
            _paginationCustoms.total = value  / paginationCount;
            _paginationCustoms.current = 0;
            tbk_PaginationCustoms.Text = (_paginationCustoms.current + 1).ToString() + "/" + (_paginationCustoms.total + 1).ToString();
            LoadCustomsData();
        }
    }

    private int PaginationCustomsCurrent
    {
        get
        {
            return _paginationCustoms.current;
        }
        set
        {
            _paginationCustoms.current = (value <= _paginationCustoms.total && value >= 0) ? value : _paginationCustoms.current;
            tbk_PaginationCustoms.Text = (_paginationCustoms.current + 1).ToString() + "/" + (_paginationCustoms.total + 1).ToString();
            LoadCustomsData();
        }
    }

    private void PaginationCustomsLeft_Click(object sender, RoutedEventArgs e)
    {
        PaginationCustomsCurrent -= 1;
    }

    private void PaginationCustomsRight_Click(object sender, RoutedEventArgs e)
    {
        PaginationCustomsCurrent += 1;
    }
    #endregion

    #region Пагинация ReagentItem
    private ObservableCollection<ReagentItem> _reagentItems;
    private void LoadReagentItemsData()
    {
        var items = _reagentItems
            .Where(i => string.IsNullOrEmpty(tbx_FilterReagentItems.Text) || i.Id.ToString().Contains(tbx_FilterReagentItems.Text) || (i.Reagent?.Name.Contains(tbx_FilterReagentItems.Text) ?? false));
        PaginationReagentItemsTotal = items.Count();
        items = items.Take(new Range(_paginationReagentItems.current * paginationCount, (_paginationReagentItems.current + 1) * paginationCount));
        lbx_ReagentItems.ItemsSource = items;
    }


    private (int total, int current) _paginationReagentItems = (0, 0);

    private int PaginationReagentItemsTotal
    {
        set
        {
            if (_paginationReagentItems.total == value / paginationCount) return;
            _paginationReagentItems.total = value  / paginationCount;
            _paginationReagentItems.current = 0;
            tbk_PaginationReagentItems.Text = (_paginationReagentItems.current + 1).ToString() + "/" + (_paginationReagentItems.total + 1).ToString();
            LoadReagentItemsData();
        }
    }

    private int PaginationReagentItemsCurrent
    {
        get
        {
            return _paginationReagentItems.current;
        }
        set
        {
            _paginationReagentItems.current = (value <= _paginationReagentItems.total && value >= 0) ? value : _paginationReagentItems.current;
            tbk_PaginationReagentItems.Text = (_paginationReagentItems.current + 1).ToString() + "/" + (_paginationReagentItems.total + 1).ToString();
            LoadReagentItemsData();
        }
    }

    private void PaginationReagentItemsLeft_Click(object sender, RoutedEventArgs e)
    {
        PaginationReagentItemsCurrent -= 1;
    }

    private void PaginationReagentItemsRight_Click(object sender, RoutedEventArgs e)
    {
        PaginationReagentItemsCurrent += 1;
    }
    #endregion

    #region Пагинация Reagents
    private ObservableCollection<Reagent> _reagents;
    private void LoadReagentsData()
    {
        var items = _reagents
            .Where(i => string.IsNullOrEmpty(tbx_FilterReagents.Text) || i.Id.ToString().Contains(tbx_FilterReagents.Text) || i.Name.Contains(tbx_FilterReagents.Text));
        PaginationReagentsTotal = items.Count();
        items = items.Take(new Range(_paginationReagents.current * paginationCount, (_paginationReagents.current + 1) * paginationCount));
        lbx_Reagents.ItemsSource = items;
    }


    private (int total, int current) _paginationReagents = (0, 0);

    private int PaginationReagentsTotal
    {
        set
        {
            if (_paginationReagents.total == value / paginationCount) return;
            _paginationReagents.total = value / paginationCount;
            _paginationReagents.current = 0;
            tbk_PaginationReagents.Text = (_paginationReagents.current + 1).ToString() + "/" + (_paginationReagents.total + 1).ToString();
            LoadReagentsData();
        }
    }

    private int PaginationReagentsCurrent
    {
        get
        {
            return _paginationReagents.current;
        }
        set
        {
            _paginationReagents.current = (value <= _paginationReagents.total && value >= 0) ? value : _paginationReagents.current;
            tbk_PaginationReagents.Text = (_paginationReagents.current + 1).ToString() + "/" + (_paginationReagents.total + 1).ToString();
            LoadReagentsData();
        }
    }

    private void PaginationReagentsLeft_Click(object sender, RoutedEventArgs e)
    {
        PaginationReagentsCurrent -= 1;
    }

    private void PaginationReagentsRight_Click(object sender, RoutedEventArgs e)
    {
        PaginationReagentsCurrent += 1;
    }
    #endregion

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        DBManager.TestConnection();
    }

    private void TextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        ((TextBox)sender).IsReadOnly = true;
    }

    private void TextBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        TextBox tbx = ((TextBox)sender);
        tbx.IsReadOnly = false;
        tbx.Focus();
        tbx.SelectAll();
    }

    private void tbx_FilterCustoms_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadCustomsData();
    }    
    
    private void tbx_FilterReagentItems_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadReagentItemsData();
    }

    private void tbx_FilterReagents_TextChanged(object sender, TextChangedEventArgs e)
    {
        LoadReagentsData();
    }

    private void btn_SaveCustoms_Click(object sender, RoutedEventArgs e)
    {
        DBManager.UpdateCustoms(_customs.ToList());
    }

    private void btn_DeleteCustoms_Click(object sender, RoutedEventArgs e)
    {
        _customs = new ObservableCollection<Custom>(DBManager.GetCustoms());
        LoadCustomsData();
    }
    private void btn_SaveReagentItems_Click(object sender, RoutedEventArgs e)
    {
        DBManager.UpdateReagentItems(_reagentItems.ToList());
    }

    private void btn_DeleteReagentItems_Click(object sender, RoutedEventArgs e)
    {
        _reagentItems = new ObservableCollection<ReagentItem>(DBManager.GetReagentItems());
        LoadReagentItemsData();
    }
    private void btn_SaveReagents_Click(object sender, RoutedEventArgs e)
    {
        DBManager.UpdateReagents(_reagents.ToList());
    }

    private void btn_DeleteReagents_Click(object sender, RoutedEventArgs e)
    {
        _reagents = new ObservableCollection<Reagent>(DBManager.GetReagents());
        LoadReagentsData();
    }
    private void btn_RemoveCustom_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Вы уверены, что хотите удалить элемент?", "Удалить?", MessageBoxButton.YesNoCancel) != MessageBoxResult.Yes) return;
        var button = (Button)sender;
        var item = _customs.FirstOrDefault(i => i.Id == ((Custom)button.Tag).Id);
        if (item is not null)
        {
            if (!DBManager.DeleteCustom(item.Id))
            {
                MessageBox.Show("Сначала удалите все экземпляры реагента, закупленные в данной закупке.");
                return;
            }
            _customs.Remove(item);
        }
        LoadCustomsData();
    }

    private void btn_RemoveReagentItem_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Вы уверены, что хотите удалить элемент?", "Удалить?", MessageBoxButton.YesNoCancel) != MessageBoxResult.Yes) return;
        var button = (Button)sender;
        var item = _reagentItems.FirstOrDefault(i => i.Id == ((ReagentItem)button.Tag).Id);
        if (item is not null)
        {
            if (!DBManager.DeleteReagentItem(item.Id))
            {
                MessageBox.Show("Не удалось удалить элемент.");
                return;
            }
            _reagentItems.Remove(item);
        }
        LoadReagentItemsData();
    }    

    private void btn_EditReagentItem_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var item = _reagentItems.FirstOrDefault(i => i.Id == ((ReagentItem)button.Tag).Id);
        var dialog = new AddOrChangeDialog(_customs.ToList(), _reagents.ToList(), item);

        dialog.ShowDialog();

        item.Reagent = dialog.Result.Reagent;
        item.Custom = dialog.Result.Custom;

        LoadReagentItemsData();
    }

    private void btn_RemoveReagent_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Вы уверены, что хотите удалить элемент?", "Удалить?", MessageBoxButton.YesNoCancel) != MessageBoxResult.Yes) return;
        var button = (Button)sender;
        var item = _reagents.FirstOrDefault(i => i.Id == ((Reagent)button.Tag).Id);
        if (item is not null)
        {
            if (!DBManager.DeleteReagent(item.Id))
            {
                MessageBox.Show("Сначала удалите все экземпляры реагента.");
                return;
            }
            _reagents.Remove(item);
        }

        LoadReagentsData();
    }

    private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (tbc.SelectedIndex == 0)
        {
            LoadCustomsData();
        }
        else if (tbc.SelectedIndex == 1)
        {
            LoadReagentItemsData();
        }
        else
        {
            LoadReagentsData();
        }
    }

    private void btn_AddCustom_Click(object sender, RoutedEventArgs e)
    {
        Custom custom = new Custom();

        custom.Id = DBManager.AddCustom(custom);
        
        _customs.Add(custom);
        LoadCustomsData();
    }

    private void btn_AddReagentItem_Click(object sender, RoutedEventArgs e)
    {
        ReagentItem item = new();
        var dialog = new AddOrChangeDialog(_customs.ToList(), _reagents.ToList(), item);

        dialog.ShowDialog();

        if (dialog.Result.Custom is not null && dialog.Result.Reagent is not null)
        {
            item.Id = DBManager.AddReagentItem(item);
            _reagentItems.Add(item);
            LoadReagentItemsData();
        }
    }

    private void btn_AddReagent_Click(object sender, RoutedEventArgs e)
    {
        Reagent reagent = new Reagent();

        reagent.Id = DBManager.AddReagent(reagent);

        _reagents.Add(reagent);
        LoadReagentsData();
    }

    private void btn_Report_Click(object sender, RoutedEventArgs e)
    {
        GenerateReportDialog dialog = new();
        bool result = dialog.ShowDialog() ?? false;
        if (result)
        {
            SaveFileDialog saveFiledialog = new();
            saveFiledialog.Filter = "Файлы результата (.pdf)|*.pdf";
            if (saveFiledialog.ShowDialog() is not null and true)
            {
                ReportGenerator generator = new();
                generator.GeneratePurchaseReport(saveFiledialog.FileName, _customs.ToList(), _reagentItems.ToList(), dialog.Result.since, dialog.Result.unitl);
            }
        }
    }
}