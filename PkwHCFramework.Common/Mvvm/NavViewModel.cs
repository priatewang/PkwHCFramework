using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace PkwHCFramework.Common.Mvvm
{
    /// <summary>
    /// 导航窗体 ViewModel — 管理左侧导航菜单和右侧页面容器。
    /// 通过 IPageResolver 解析页面，消除字符串反射（P3-3）。
    /// </summary>
    public class NavViewModel : BaseViewModel
    {
        private readonly IPageResolver _pageResolver;

        #region 构造函数

        /// <summary>
        /// 通过 DI 注入页面解析器。
        /// </summary>
        /// <param name="pageResolver">页面解析器（由主项目的 PageNavigationRegistry 实现）</param>
        public NavViewModel(IPageResolver pageResolver)
        {
            _pageResolver = pageResolver ?? throw new System.ArgumentNullException(nameof(pageResolver));
            NavigationButtons = new List<NavigationButton>();
            // Init() 不再从构造函数调用。
            // 原因：C# 先执行 base() 构造函数再执行子类构造函数体，
            // 如果子类在构造函数体中初始化字段，Init() 会看到 null。
            // 改为在 Autofac OnActivated 回调中调用，确保依赖注入完整后再初始化。
        }

        #endregion

        #region 基础属性

        private FrameworkElement? _currentPage;

        /// <summary>
        /// 当前显示的页面控件
        /// </summary>
        public FrameworkElement? CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        /// <summary>
        /// 导航按钮集合
        /// </summary>
        public List<NavigationButton> NavigationButtons { get; set; }

        #endregion

        #region 命令

        /// <summary>
        /// 切换页面命令 — 左侧导航按钮点击时触发
        /// </summary>
        public ICommand ChangePageCommand =>
            new RelayCommand<string>(pageName =>
            {
                if (!string.IsNullOrEmpty(pageName))
                {
                    ChangePage(pageName);
                }
            });

        #endregion

        #region 导航逻辑

        /// <summary>
        /// 子类重写以初始化导航菜单。
        /// </summary>
        public virtual void Init() { }

        /// <summary>
        /// 页面跳转 — 先停用旧页面，再激活新页面。
        /// </summary>
        /// <param name="pageKey">菜单键（如 "Home"），对应 Menu.txt 的第一列</param>
        protected async void ChangePage(string pageKey)
        {
            // 1. 停用旧页面
            if (CurrentPage is FrameworkElement oldPage
                && oldPage.DataContext is PageViewModel oldVm)
            {
                await oldVm.OnNavigatedFromAsync();
            }

            // 2. 通过 IPageResolver 获取新页面（替代字符串反射）
            var newPage = _pageResolver.CreatePage(pageKey);
            if (newPage == null)
            {
                CurrentPage = new TextBlock { Text = $"页面不存在: {pageKey}" };
                return;
            }

            // 3. 更新导航按钮选中状态
            foreach (var btn in NavigationButtons)
            {
                btn.IsChecked = btn.CommandParameter == pageKey;
            }

            // 4. 激活新页面
            CurrentPage = newPage;
            if (newPage.DataContext is PageViewModel newVm)
            {
                await newVm.OnNavigatedToAsync();
            }
        }

        #endregion
    }
}
