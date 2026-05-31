using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LaboratoryDataModel.Model
{
    public class Biomaterial
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ReceievedDate { get; set; } = null;
        public DateTime? CompleteDate { get; set; } = null;
        public string? ReceievedDateString { get => "Получен: " + ReceievedDate?.ToString("dd.MM.yyyy") ?? ""; }
        public string? OrderDateString { get => OrderDate.ToString("dd.MM.yyyy"); }
        public Visibility VisibileRecieve { 
            get => CompleteDate is not null && ReceievedDate is null ? Visibility.Visible : Visibility.Hidden; }
        public Visibility VisibileRecieveDate { 
            get => ReceievedDate is not null ? Visibility.Visible : Visibility.Hidden; }
        public Visibility VisibileCancel { 
            get => Status != "Отменен" && CompleteDate is null && ReceievedDate is null ? Visibility.Visible : Visibility.Hidden; }
        public string Status { get; set; } = "";
        public int OrderereId { get; set; }
    }
}
