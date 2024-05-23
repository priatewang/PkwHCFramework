using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using PkwDevFramework.WpfMvvm;

namespace PkwHCFramework.App.ViewModels
{
    public class MainViewModel : NavViewModel
    {
        public MainViewModel() { }

        public override void Init()
        {
            ViewNamespace = "PkwHCFramework.App.Pages";
            ResourceDictionary resources = Application.Current.Resources;
            NavigationButtons.Add(
                new NavigationButton
                {
                    Content = "主  页",
                    IsChecked = true,
                    CommandParameter = "HomePage",
                    IconGeometry = (Geometry)resources["HomeGeometry"]
                }
            );
            ChangePage("HomePage");
        }
    }
}
