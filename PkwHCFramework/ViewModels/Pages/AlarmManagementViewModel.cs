using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Data;
using PkwDevFramework.Common;
using PkwDevFramework.WpfMvvm;
using PkwHCFramework.Entity.DomainModels;

namespace PkwHCFramework.ViewModels.Pages
{
    public class AlarmManagementViewModel : PageViewModel
    {
        private Repository<Alarm> _repository;
        private List<Alarm> _alarms;
        private int _selectedLevel = 0;
        private int _selectedStatus = 0;
        private DateTime _startTime = default(DateTime);
        private DateTime _endTime = default;
        private int _pageCount;

        public List<string> Levels { get; set; } = new List<string> { "", "提示", "一般告警", "严重告警" };
        public List<string> Statuses { get; set; } = new List<string> { "", "报警中", "已处理", "忽略" };

        public int SelectedLevel
        {
            get { return _selectedLevel; }
            set { SetProperty(ref _selectedLevel, value); }
        }
        public int SelectedStatus
        {
            get { return _selectedStatus; }
            set { SetProperty(ref _selectedStatus, value); }
        }
        public DateTime StartTime
        {
            get { return _startTime; }
            set { SetProperty(ref _startTime, value); }
        }
        public DateTime EndTime
        {
            get { return _endTime; }
            set { SetProperty(ref _endTime, value); }
        }
        public int PageIndex { get; set; } = 1;
        public int PageCount
        {
            get { return _pageCount; }
            set { SetProperty(ref _pageCount, value); }
        }

        public List<Alarm> Alarms
        {
            get { return _alarms; }
            set { SetProperty(ref _alarms, value); }
        }

        public ICommand PageUpdatedCmd =>
            new RelayCommand<FunctionEventArgs<int>>(args =>
            {
                Search(args.Info);
            });

        public ICommand SearchCmd =>
            new RelayCommand<object>(o =>
            {
                Search();
            });

        public ICommand ClearCmd =>
            new RelayCommand<object>(o =>
            {
                SelectedLevel = 0;
                SelectedStatus = 0;
                StartTime = default;
                EndTime = default;
                Search();
            });
        public ICommand AlarmDealCmd => new RelayCommand<object>(o => { });

        public ICommand IgnoreCmd => new RelayCommand<object>(o => { });

        public AlarmManagementViewModel(Repository<Alarm> repository)
        {
            _repository = repository;
            Search();
        }

        void Search(int index = 1)
        {
            int total = 0;
            int pageCount = 0;
            Alarms = _repository
                .AsQueryable()
                .WhereIF(SelectedLevel > 0, w => w.Level == SelectedLevel)
                .WhereIF(SelectedStatus > 0, w => w.Status == SelectedStatus)
                .WhereIF(
                    StartTime != default && EndTime != default,
                    w => w.AlarmTime >= StartTime && w.AlarmTime < EndTime
                )
                .ToPageList(index, 10, ref total, ref pageCount);
            PageCount = pageCount;
        }
    }
}
