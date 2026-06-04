using System;
using Autofac;

namespace PkwHCFramework.Common.IoC
{
    /// <summary>
    /// 全局 IoC 容器桥接 — 提供静态 Resolve 方法。
    /// 注意：这是临时方案，推荐使用构造函数注入。
    /// 在主项目 ViewModelLocator 中通过 SetContainer 初始化。
    /// </summary>
    public class IocContainer
    {
        private static IContainer? _container;

        /// <summary>
        /// 设置全局 IoC 容器实例。
        /// 应在应用程序启动时调用一次。
        /// </summary>
        /// <param name="container">Autofac 容器</param>
        public static void SetContainer(IContainer container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        /// <summary>
        /// 从全局容器中解析服务实例。
        /// 推荐优先使用构造函数注入；仅在无法通过 DI 获取的静态/工具场景使用。
        /// </summary>
        /// <typeparam name="T">要解析的服务类型</typeparam>
        /// <returns>服务实例</returns>
        /// <exception cref="InvalidOperationException">容器未初始化时抛出</exception>
        public static T Resolve<T>() where T : notnull
        {
            if (_container == null)
            {
                throw new InvalidOperationException(
                    "IoC 容器尚未初始化。请在应用启动时调用 IocContainer.SetContainer(container)。"
                );
            }

            return _container.Resolve<T>();
        }
    }
}
