using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using PkwDevFramework.WpfMvvm;
using PkwHCFramework.Core;

namespace PkwHCFramework.ViewModels.Pages
{
    public class DataMonitorViewModel : PageViewModel
    {
        private DataMonitorService _dataMonitorService;

        public DataMonitorViewModel(DataMonitorService dataMonitorService)
        {
            _dataMonitorService = dataMonitorService;
        }
    }
}
