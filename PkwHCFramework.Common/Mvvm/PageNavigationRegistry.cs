using System;
using System.Collections.Generic;
using System.Windows;
using Autofac;
using PkwHCFramework.Common.Mvvm;

namespace PkwHCFramework.Models
{
    /// <summary>
    /// 页面导航注册表 — 集中管理菜单键到 Page 类型的映射。
    /// 实现 IPageResolver 接口，供 NavViewModel 通过 DI 使用，
    /// 消除原有的 ViewNamespace 字符串拼接反射方式（P3-3）。
    /// 
    /// 使用方式：
    /// <code>
    /// var registry = container.Resolve&lt;PageNavigationRegistry&gt;();
    /// registry.Register("Home", typeof(HomePage));
    /// var page = registry.CreatePage("Home"); // → HomePage 实例
    /// </code>
    /// </summary>
    public class PageNavigationRegistry : IPageResolver
    {
        private readonly IComponentContext _container;

        /// <summary>
        /// 菜单键 → Page 类型映射（如 "Home" → typeof(HomePage)）
        /// </summary>
        private readonly Dictionary<string, Type> _pageMap = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 所有页面的命名空间（对应 Pages 目录）
        /// </summary>
        public const string PageNamespace = "PkwHCFramework.Pages";

        /// <summary>
        /// 通过 DI 注入 Autofac 容器，使页面可以通过容器创建（支持构造函数注入）。
        /// </summary>
        public PageNavigationRegistry(IComponentContext container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        /// <summary>
        /// 注册一个页面映射。
        /// </summary>
        /// <param name="menuKey">菜单键（与 Menu.txt 第一列一致）</param>
        /// <param name="pageType">页面类型</param>
        public PageNavigationRegistry Register(string menuKey, Type pageType)
        {
            if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
            {
                throw new ArgumentException(
                    $"页面类型 '{pageType.FullName}' 必须继承自 FrameworkElement。",
                    nameof(pageType)
                );
            }

            _pageMap[menuKey] = pageType;
            return this;
        }

        // ==================== IPageResolver 实现 ====================

        /// <inheritdoc />
        public Type? GetPageType(string menuKey)
        {
            return _pageMap.TryGetValue(menuKey, out var type) ? type : null;
        }

        /// <inheritdoc />
        public FrameworkElement? CreatePage(string menuKey)
        {
            var pageType = GetPageType(menuKey);
            if (pageType == null) return null;

            // 尝试通过 DI 容器创建（支持构造函数注入），失败则回退到反射
            try
            {
                if (_container.TryResolve(pageType, out var instance)
                    && instance is FrameworkElement element)
                {
                    return element;
                }
            }
            catch
            {
                // DI 解析失败，回退到 Activator
            }

            return (FrameworkElement?)Activator.CreateInstance(pageType);
        }

        // ==================== 查询方法 ====================

        /// <summary>
        /// 根据菜单键获取 Page 类名（用于导航参数传递）。
        /// 未注册时返回 null。
        /// </summary>
        public string? GetPageName(string menuKey)
        {
            return _pageMap.TryGetValue(menuKey, out var type) ? type.Name : null;
        }

        /// <summary>
        /// 检查菜单键是否已注册对应页面。
        /// </summary>
        public bool IsRegistered(string menuKey) => _pageMap.ContainsKey(menuKey);
    }
}
