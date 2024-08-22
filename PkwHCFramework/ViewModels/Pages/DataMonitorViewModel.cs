using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using PkwDevFramework.WpfMvvm;
using PkwHCFramework.Core;
using PkwHCFramework.Dialogs;
using PkwHCFramework.Models;
using SqlSugar;

namespace PkwHCFramework.ViewModels.Pages
{
    public class DataMonitorViewModel : PageViewModel
    {
        private DataMonitorService _dataMonitorService;
        private string _runStatus;
        private string _product;
        private int _punchingSpeed;
        private int _punchingCount;
        private List<DataPoint> _datas;

        public string RunStatus
        {
            get { return _runStatus; }
            set { SetProperty(ref _runStatus, value); }
        }

        public string Product
        {
            get { return _product; }
            set { SetProperty(ref _product, value); }
        }

        public List<DataPoint> Datas
        {
            get { return _datas; }
            set { SetProperty(ref _datas, value); }
        }

        public ICommand ControlCommand
        {
            get =>
                new RelayCommand<object>(obj =>
                {
                    string controlText = obj.ToString();
                    var controls = controlText.Split('-');
                    var point = Datas.Find(x => x.PointNum == controls[0]);
                    if (point == null)
                    {
                        MessageBox.Show("命令配置错误");
                        return;
                    }
                    var value = controls[1] == "On";
                    point.Model.WriteValue = value;
                    _dataMonitorService.Write(point.Model.DeviceId, point.Model);
                });
        }

        public ICommand SetPoitnValueCmd
        {
            get =>
                new RelayCommand<DataPoint>(obj =>
                {
                    if (obj.IsOnOff)
                    {
                        var dialog = new SetIODialog(obj.Model);
                        if (dialog.ShowDialog().Value)
                        {
                            _dataMonitorService.Write(obj.Model.DeviceId, obj.Model);
                        }
                    }
                    else
                    {
                        var dialog = new SetValueDialog(obj.Model);
                        if (dialog.ShowDialog().Value)
                        {
                            _dataMonitorService.Write(obj.Model.DeviceId, obj.Model);
                        }
                    }
                });
        }

        public DataMonitorViewModel(DataMonitorService dataMonitorService)
        {
            _dataMonitorService = dataMonitorService;

            var points = _dataMonitorService.AllPoints.Where(x => x.Tag == "Data");
            Datas = points.Select(x => new DataPoint(x)).ToList();

            ThreadPool.QueueUserWorkItem(Update);
        }

        void Update(object obj)
        {
            while (true)
            {
                Datas.ForEach(x => x.UpdateValue());
                if (Datas[0].CurrentValue != null)
                {
                    RunStatus = RunStatusText((short)Datas[0].CurrentValue);
                }
                Thread.Sleep(500);
            }
        }

        /// <summary>
        /// 运行状态文本转换
        /// 0：离线，1：待机，2：运行，3：报警
        /// </summary>
        /// <param name="runStatus"></param>
        /// <returns></returns>
        string RunStatusText(int runStatus)
        {
            return runStatus switch
            {
                0 => "离线",
                1 => "待机",
                2 => "运行",
                3 => "报警",
                _ => "未知",
            };
        }
    }
}
