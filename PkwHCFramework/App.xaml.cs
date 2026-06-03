using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Serilog;
using Serilog.Events;

namespace PkwHCFramework
{
    /// <summary>
    /// 应用入口 — 负责日志初始化、全局异常捕获、生命周期管理
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 初始化 Serilog 日志系统
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "app-.log");
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Debug(restrictedToMinimumLevel: LogEventLevel.Debug)
                .WriteTo.Async(a => a.File(
                    logPath,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                ))
                .CreateLogger();

            Log.Information("========== 应用启动 ==========");

            // 注册全局异常处理
            RegisterGlobalExceptionHandlers();

            Log.Information("应用初始化完成");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.Information("========== 应用退出 (ExitCode={ExitCode}) ==========", e.ApplicationExitCode);
            Log.CloseAndFlush();
            base.OnExit(e);
        }

        /// <summary>
        /// 注册三层全局异常捕获：UI线程 → 后台Task → 兜底
        /// </summary>
        private void RegisterGlobalExceptionHandlers()
        {
            // 1. UI 线程未处理异常（WPF 调度器）
            DispatcherUnhandledException += (sender, args) =>
            {
                Log.Error(args.Exception, "UI 线程未处理异常");
                ShowFriendlyError(args.Exception, "UI 线程异常");
                args.Handled = true; // 阻止进程崩溃
            };

            // 2. 后台 Task 未观察异常
            TaskScheduler.UnobservedTaskException += (sender, args) =>
            {
                Log.Error(args.Exception, "后台任务未观察异常");
                args.SetObserved(); // 标记已观察，阻止进程崩溃
            };

            // 3. AppDomain 兜底异常（无法恢复）
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                var ex = args.ExceptionObject as Exception;
                Log.Fatal(ex, "未处理的 AppDomain 异常，应用即将崩溃");
            };
        }

        /// <summary>
        /// 向用户展示友好的错误提示（不依赖 HandyControl，避免循环依赖）
        /// </summary>
        private void ShowFriendlyError(Exception ex, string context)
        {
            try
            {
                var message = $"发生未预期错误。\n\n" +
                              $"上下文：{context}\n" +
                              $"错误信息：{ex.Message}\n\n" +
                              $"详细信息已记录到日志文件。";

                MessageBox.Show(
                    message,
                    "系统异常",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            catch
            {
                // 如果 MessageBox 自身也失败，静默忽略
            }
        }
    }
}
