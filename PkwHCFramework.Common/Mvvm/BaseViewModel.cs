using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PkwHCFramework.Common.Mvvm
{
    /// <summary>
    /// MVVM 基础 ViewModel — 所有 ViewModel 的基类。
    /// 提供属性变更通知、繁忙状态、错误处理、异步初始化。
    /// </summary>
    public class BaseViewModel : ObservableObject
    {
        #region 繁忙状态

        private bool _isBusy;

        /// <summary>
        /// 是否正在执行异步操作。可绑定到 UI 的进度指示器。
        /// </summary>
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    OnPropertyChanged(nameof(IsNotBusy));
                }
            }
        }

        /// <summary>
        /// IsBusy 的反向属性，便于 XAML 绑定（无需转换器）。
        /// </summary>
        public bool IsNotBusy => !_isBusy;

        #endregion

        #region 错误状态

        private string? _errorMessage;

        /// <summary>
        /// 当前错误消息。非 null 表示存在错误。
        /// </summary>
        public string? ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        /// <summary>
        /// 是否存在错误。
        /// </summary>
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        #endregion

        #region 生命周期

        /// <summary>
        /// 异步初始化。在 ViewModel 创建后、页面显示前调用。
        /// 子类重写以加载初始数据。
        /// </summary>
        public virtual Task InitializeAsync() => Task.CompletedTask;

        #endregion

        #region 辅助方法

        /// <summary>
        /// 安全执行异步操作：自动设置 IsBusy、捕获异常并设置 ErrorMessage。
        /// 如果已在忙碌中则忽略此次调用。
        /// </summary>
        /// <param name="operation">要执行的异步操作</param>
        /// <param name="caller">调用方方法名（自动填充）</param>
        protected async Task ExecuteAsync(Func<Task> operation, [CallerMemberName] string? caller = null)
        {
            if (_isBusy) return;

            try
            {
                IsBusy = true;
                ErrorMessage = null;
                await operation();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                OnError(ex, caller);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 错误回调。子类可重写以记录日志或显示对话框。
        /// </summary>
        /// <param name="exception">异常</param>
        /// <param name="caller">调用方方法名</param>
        protected virtual void OnError(Exception exception, string? caller)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[{GetType().Name}.{caller}] 错误: {exception.Message}"
            );
        }

        #endregion
    }
}
