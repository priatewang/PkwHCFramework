using System;

namespace PkwHCFramework.Core.Services
{
    /// <summary>
    /// 日志服务接口 — 统一的日志记录抽象
    /// </summary>
    public interface ILogService
    {
        void Debug(string message);
        void Info(string message);
        void Warning(string message);
        void Error(string message);
        void Error(Exception exception, string message);
        void Fatal(string message);
        void Fatal(Exception exception, string message);
    }
}
