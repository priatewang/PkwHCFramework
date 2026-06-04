using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using PkwHCFramework.Common.Mvvm;
using PkwHCFramework.Models;

namespace PkwHCFramework.ViewModels
{
    /// <summary>
    /// 主窗口 ViewModel — 管理左侧导航菜单和页面切换。
    /// 通过构造函数注入 IPageResolver（PageNavigationRegistry 实现），
    /// 消除原有的 ViewNamespace 字符串拼接 + 反射方式（P3-3）。
    /// </summary>
    public class MainViewModel : NavViewModel
    {
        private readonly PageNavigationRegistry _pageRegistry;

        /// <summary>
        /// 通过构造函数注入页面导航注册表。
        /// NavViewModel 基类通过 IPageResolver 接口使用它做页面解析。
        /// MainViewModel 额外持有具体类型用于 IsRegistered 等查询。
        /// </summary>
        /// <param name="pageRegistry">页面导航注册表（同时注册为 IPageResolver 和 PageNavigationRegistry）</param>
        public MainViewModel(PageNavigationRegistry pageRegistry)
            : base(pageRegistry) // 传入基类作为 IPageResolver
        {
            _pageRegistry = pageRegistry
                ?? throw new ArgumentNullException(nameof(pageRegistry));
        }

        public override void Init()
        {
            MenuInit();
            ChangePage("Home");
        }

        private void MenuInit()
        {
            try
            {
                var resources = Application.Current.Resources;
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
                    if (string.IsNullOrWhiteSpace(item)) continue;

                    var values = item.Split(',');
                    // 字段数不足时跳过（需三列：页面编码, 显示名称, Icon资源名）
                    if (values.Length < 3)
                    {
                        System.Diagnostics.Debug.WriteLine($"[MenuInit] 菜单行字段不足（需3列），跳过: {item}");
                        continue;
                    }

                    var pageKey = values[0];
                    var displayName = values[1];
                    var iconKey = values[2] + "Geometry";

                    // 校验页面是否已在 PageNavigationRegistry 中注册
                    if (!_pageRegistry.IsRegistered(pageKey))
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"[MenuInit] 页面 '{pageKey}' 未在 PageNavigationRegistry 中注册，跳过菜单项"
                        );
                        continue;
                    }

                    // 图标资源不存在时跳过
                    if (!resources.Contains(iconKey))
                    {
                        System.Diagnostics.Debug.WriteLine($"[MenuInit] 图标资源不存在: {iconKey}");
                        continue;
                    }

                    NavigationButtons.Add(new NavigationButton
                    {
                        Content = displayName,
                        IsChecked = false,
                        CommandParameter = pageKey, // 直接传菜单键，NavViewModel.ChangePage 会传给 IPageResolver
                        IconGeometry = (Geometry)resources[iconKey]
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MenuInit] 菜单初始化异常: {ex.Message}");
            }
        }
    }
}
