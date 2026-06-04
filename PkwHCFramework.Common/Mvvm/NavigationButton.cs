using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PkwHCFramework.Common.Mvvm
{
    /// <summary>
    /// 导航按钮数据模型 — 左侧菜单中每个按钮绑定此类型。
    /// </summary>
    public class NavigationButton : ObservableObject
    {
        private bool _isChecked;

        /// <summary>
        /// 按钮显示文本
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 按钮图标（Geometry 资源）
        /// </summary>
        public Geometry? IconGeometry { get; set; }

        /// <summary>
        /// 点击时传递的页面键（对应 Menu.txt 第一列）
        /// </summary>
        public string CommandParameter { get; set; } = string.Empty;

        /// <summary>
        /// 是否选中（RadioButton 绑定）
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }
}
