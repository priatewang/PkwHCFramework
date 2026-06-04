using System;
using Autofac;
using Microsoft.Extensions.Configuration;
using PkwDevFramework.Common;
using PkwHCFramework.Common.IoC;
using PkwHCFramework.Common.Mvvm;
using PkwHCFramework.Models;
using PkwHCFramework.Pages;
using PkwHCFramework.ViewModels.Pages;
using SqlSugar;

namespace PkwHCFramework.ViewModels
{
    /// <summary>
    /// ViewModel 定位器 — 负责 IoC 容器初始化、服务注册、VM 暴露。
    /// 通过 App.xaml 资源字典实例化，供 XAML DataContext 绑定使用。
    /// </summary>
    public class ViewModelLocator
    {
        private readonly IContainer _container;

        public ViewModelLocator()
        {
            var builder = new ContainerBuilder();

            // ==================== 配置 ====================
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            builder.RegisterInstance(configuration).As<IConfiguration>();

            // ==================== 数据库 ====================
            builder.Register<ISqlSugarClient>(context =>
            {
                var connectionString = configuration.GetConnectionString("mysql");
                var db = new SqlSugarClient(new ConnectionConfig()
                {
                    ConnectionString = connectionString,
                    DbType = DbType.MySql,
                    IsAutoCloseConnection = true,
                });
                db.Aop.OnLogExecuted = (sql, par) =>
                {
                    // 调试时可启用 SQL 日志
                    // System.Diagnostics.Debug.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} SQL: {sql}");
                };
                return db;
            });
            builder.RegisterGeneric(typeof(Repository<>));

            // ==================== 页面导航注册表（实现 IPageResolver） ====================
            // 同时注册为 IPageResolver（NavViewModel 使用）和具体类型（MainViewModel 使用）
            // 合并为一次注册：确保 OnActivated 在任意解析路径下都会触发
            builder.RegisterType<PageNavigationRegistry>()
                   .AsSelf()
                   .As<IPageResolver>()
                   .OnActivated(e =>
                   {
                       // 集中注册所有页面映射（新增页面在此添加一行）
                       e.Instance
                           .Register("Home", typeof(HomePage));
                       // .Register("DataMonitor", typeof(DataMonitorPage));
                       // .Register("CurveDetection", typeof(CurveDetectionPage));
                       // .Register("History", typeof(HistoryPage));
                       // .Register("User", typeof(UserPage));
                   })
                   .SingleInstance();

            // ==================== ViewModel ====================
            builder.RegisterType<MainViewModel>()
                   .OnActivated(e => e.Instance.Init())
                   .SingleInstance();
            builder.RegisterType<HomeViewModel>();

            // ==================== 容器构建 ====================
            _container = builder.Build();
            IocContainer.SetContainer(_container);
        }

        #region ViewModel 实例（供 XAML DataContext 绑定）

        /// <summary>
        /// 主窗口 ViewModel
        /// </summary>
        public MainViewModel Main => _container.Resolve<MainViewModel>();

        /// <summary>
        /// 主页 ViewModel
        /// </summary>
        public HomeViewModel Home => _container.Resolve<HomeViewModel>();

        #endregion
    }
}
