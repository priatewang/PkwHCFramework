using System;
using System.Windows;

namespace PkwHCFramework.Common.Mvvm
{
    /// <summary>
    /// 页面解析器接口 — 将菜单键映射到页面类型，支持 DI 创建。
    /// 由主项目实现（如 PageNavigationRegistry），注入到 NavViewModel 中，
    /// 消除原有的字符串拼接 + 反射方式（P3-3）。
    /// </summary>
    public interface IPageResolver
    {
        /// <summary>
        /// 根据菜单键获取页面类型。
        /// </summary>
        /// <param name="menuKey">菜单键（与 Menu.txt 第一列对应）</param>
        /// <returns>页面类型，未注册时返回 null</returns>
        Type? GetPageType(string menuKey);

        /// <summary>
        /// 根据菜单键创建页面实例。
        /// 支持通过 DI 容器创建，使页面可以构造函数注入。
        /// </summary>
        /// <param name="menuKey">菜单键</param>
        /// <returns>页面实例，未注册或创建失败时返回 null</returns>
        FrameworkElement? CreatePage(string menuKey);
    }
}
