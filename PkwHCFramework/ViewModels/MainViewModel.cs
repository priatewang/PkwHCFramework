using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using PkwDevFramework.WpfMvvm;

namespace PkwHCFramework.ViewModels
{
    public class MainViewModel : NavViewModel
    {
        public MainViewModel() { }

        public override void Init()
        {
            ViewNamespace = "PkwHCFramework.Pages";
            MenuInit();
            ChangePage("HomePage");
        }

        private void MenuInit()
        {
            try
            {
                ResourceDictionary resources = Application.Current.Resources;
                var menuPath = "Config\\Menu.txt";
                if (!File.Exists(menuPath))
                {
                    System.Diagnostics.Debug.WriteLine($"[MenuInit] 菜单文件不存在: {menuPath}");
                    return;
                }
                var lines = File.ReadAllLines(menuPath);
                foreach (var item in lines)
                {
                    // 跳过空行
                    if (string.IsNullOrWhiteSpace(item))
                    {
                        continue;
                    }

                    var values = item.Split(',');
                    // 字段数不足时跳过（需三列：页面编码,页面名称,Icon资源名）
                    if (values.Length < 3)
                    {
                        System.Diagnostics.Debug.WriteLine($"[MenuInit] 菜单行字段不足（需3列），跳过: {item}");
                        continue;
                    }

                    var pageKey = values[0];
                    var displayName = values[1];
                    var iconKey = values[2] + "Geometry";

                    // 图标资源不存在时跳过
                    if (!resources.Contains(iconKey))
                    {
                        System.Diagnostics.Debug.WriteLine($"[MenuInit] 图标资源不存在: {iconKey}");
                        continue;
                    }

                    NavigationButtons.Add(
                        new NavigationButton
                        {
                            Content = displayName,
                            IsChecked = true,
                            CommandParameter = pageKey + "Page",
                            IconGeometry = (Geometry)resources[iconKey]
                        }
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MenuInit] 菜单初始化异常: {ex.Message}");
            }
        }
    }
}
