using System;
using System.Threading.Tasks;

namespace PkwHCFramework.Common.Mvvm
{
    /// <summary>
    /// 页面 ViewModel 基类 — 提供完整的页面生命周期。
    /// 每个页面对应的 ViewModel 继承此类。
    /// 
    /// 生命周期顺序：
    ///   InitializeAsync → OnLoaded（视图加载完成）→ OnNavigatedToAsync（页面激活）
    ///   → OnNavigatedFromAsync（页面离开）→ OnNavigatedToAsync（再次激活）...
    /// </summary>
    public class PageViewModel : BaseViewModel
    {
        private bool _isFirstNavigation = true;

        #region 异步生命周期（推荐使用）

        /// <summary>
        /// 导航到本页面时调用（页面变为可见）。
        /// 首次导航时会先调用 InitializeAsync。
        /// </summary>
        public virtual async Task OnNavigatedToAsync()
        {
            if (_isFirstNavigation)
            {
                _isFirstNavigation = false;
                await InitializeAsync();
            }
        }

        /// <summary>
        /// 从本页面导航离开时调用。
        /// 可用于保存状态、释放资源等清理工作。
        /// </summary>
        public virtual Task OnNavigatedFromAsync() => Task.CompletedTask;

        /// <summary>
        /// 视图加载完成后调用（UserControl.Loaded 事件触发时）。
        /// 此时 XAML 元素已可访问，适合做 UI 相关的初始化。
        /// </summary>
        public virtual void OnLoaded() { }


        /// <summary>
        /// [已弃用] 请使用 <see cref="OnNavigatedToAsync"/>。
        /// </summary>
        [Obsolete("使用 OnNavigatedToAsync 替代", false)]
        public virtual void PageActiving(object sender, EventArgs e) { }

        /// <summary>
        /// [已弃用] 请使用 <see cref="OnNavigatedFromAsync"/>。
        /// </summary>
        [Obsolete("使用 OnNavigatedFromAsync 替代", false)]
        public virtual void PageInactived(object sender, EventArgs e) { }


    }
}
