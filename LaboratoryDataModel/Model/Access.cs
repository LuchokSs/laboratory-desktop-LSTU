using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LaboratoryDataModel.Model
{
    public class Access
    {
        public int Id { get; set; }
        public List<AccessTarget> AccessTargets { get; set; } = [];
        public required Worker Worker { get; set; }
        public DateTime AccessBegin { get; set; } = DateTime.Now;
        public TimeSpan? Duration { get; set; } = null;

        public string AccessDateString
        {
            get => AccessBegin.ToString("dd.MM.yyyy");
        }

        public string AccessTargetInfo
        {
            get => string.Join(", ", AccessTargets.Select(at => at.Name));
        }

        public string AccessDurationString
        {
            get => Duration?.ToString() ?? "Не завершен";
        }

        public Visibility AccessCloseVisible
        {
            get => Duration is null ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
