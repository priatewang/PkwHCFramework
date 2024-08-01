using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using PkwDevFramework.Common;
using PkwDevFramework.WpfMvvm;
using PkwHCFramework.Entity;

namespace PkwHCFramework.ViewModels.Pages
{
    public class AlarmManagementViewModel : PageViewModel
    {
        private Repository<Alarm> _repository;
        private List<Alarm> _alarms;

        public List<string> Levels { get; set; } = new List<string> { "提示", "一般告警", "严重告警" };
        public List<string> Statuses { get; set; } = new List<string> { "报警中", "已处理", "忽略" };

        public int SelectedLevel { get; set; } = -1;

        public int SelectedStatus { get; set; } = -1;

        public DateTime StartTime { get; set; } = default(DateTime);

        public DateTime EndTime { get; set; } = default;

        public int PageIndex { get; set; } = 1;
        public int PageCount { get; set; }

        public List<Alarm> Alarms
        {
            get { return _alarms; }
            set { SetProperty(ref _alarms, value); }
        }

        public ICommand PageUpdatedCmd =>
            new RelayCommand<object>(o =>
            {
                Search();
            });

        public ICommand SearchCmd =>
            new RelayCommand<object>(o =>
            {
                Search();
            });

        public ICommand AlarmDealCmd => new RelayCommand<object>(o => { });

        public ICommand IgnoreCmd => new RelayCommand<object>(o => { });

        public AlarmManagementViewModel(Repository<Alarm> repository)
        {
            _repository = repository;
            Search();
        }

        void Search()
        {
            Alarms = _repository
                .AsQueryable()
                .WhereIF(SelectedLevel > -1, w => w.Level == (SelectedLevel + 1))
                .WhereIF(SelectedStatus > -1, w => w.Status == SelectedStatus)
                .WhereIF(
                    StartTime != default && EndTime != default,
                    w => w.AlarmTime >= StartTime && w.AlarmTime < EndTime
                )
                .ToPageList(PageIndex, 20);
        }
    }
}
