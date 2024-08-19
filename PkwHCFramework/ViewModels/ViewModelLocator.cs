using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using PkwDevFramework.Common;
using PkwDevFramework.WpfMvvm;
using PkwHCFramework.Core;
using PkwHCFramework.Entity;
using PkwHCFramework.ViewModels.Pages;
using SqlSugar;

namespace PkwHCFramework.ViewModels
{
    /// <summary>
    /// VM定位器
    /// </summary>
    public class ViewModelLocator
    {
        public ViewModelLocator()
        {
            //实现依赖注入，IOC容器创建
            ContainerBuilder builder = new ContainerBuilder();
            #region 数据库注册

            //数据库注册
            builder.Register<ISqlSugarClient>(context =>
            {
                var connectionString = "Data Source=mydatabase.db;";
                SqlSugarClient db = new SqlSugarClient(
                    new ConnectionConfig()
                    {
                        ConnectionString = connectionString,
                        DbType = DbType.Sqlite,
                        IsAutoCloseConnection = true,
                    }
                );
                db.Aop.OnLogExecuted = (sql, par) => {
                    //Console.WriteLine();
                    //Console.WriteLine($"{DateTime.Now.ToString()}--sql语句：{sql}");
                    //Console.WriteLine("-------------------------------------");
                };

                return db;
            });
            //注册仓储
            builder.RegisterGeneric(typeof(Repository<>));
            #endregion

            //注册VM
            builder.RegisterType<MainViewModel>();
            builder.RegisterType<HomeViewModel>();
            builder.RegisterType<DataMonitorViewModel>();
            //注册Page
            builder.RegisterType<CurveDetectionViewModel>();
            builder.RegisterType<AlarmManagementViewModel>();

            //注册服务
            builder.RegisterType<DataMonitorService>().SingleInstance();

            //创建Ioc容器
            IocContainer.SetContainer(builder.Build());

            //创建单例
            IocContainer.Resolve<DataMonitorService>();
        }

        #region ViewModel实例


        public MainViewModel Main
        {
            get { return IocContainer.Resolve<MainViewModel>(); }
        }

        public HomeViewModel Home
        {
            get { return IocContainer.Resolve<HomeViewModel>(); }
        }
        public DataMonitorViewModel DataMonitor
        {
            get { return IocContainer.Resolve<DataMonitorViewModel>(); }
        }
        public AlarmManagementViewModel AlarmManagement
        {
            get { return IocContainer.Resolve<AlarmManagementViewModel>(); }
        }
        public CurveDetectionViewModel CurveDetection
        {
            get { return IocContainer.Resolve<CurveDetectionViewModel>(); }
        }

        #endregion
    }
}
