using System.Threading.Tasks;

namespace PkwHCFramework.Core.Services
{
    /// <summary>
    /// 对话框服务接口 — 封装用户交互对话框，便于单元测试和跨平台
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// 显示消息提示
        /// </summary>
        void ShowMessage(string message, string title = "提示");

        /// <summary>
        /// 显示确认对话框
        /// </summary>
        bool ShowConfirm(string message, string title = "确认");

        /// <summary>
        /// 显示警告对话框
        /// </summary>
        void ShowWarning(string message, string title = "警告");

        /// <summary>
        /// 显示错误对话框
        /// </summary>
        void ShowError(string message, string title = "错误");

        /// <summary>
        /// 打开文件选择对话框，返回文件路径（取消返回 null）
        /// </summary>
        Task<string> OpenFileAsync(string filter = "所有文件|*.*", string title = "选择文件");
    }
}
