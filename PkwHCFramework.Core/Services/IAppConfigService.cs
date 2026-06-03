namespace PkwHCFramework.Core.Services
{
    /// <summary>
    /// 应用配置服务接口 — 提供对 appsettings.json 等配置源的统一访问
    /// </summary>
    public interface IAppConfigService
    {
        /// <summary>
        /// 获取连接字符串
        /// </summary>
        string GetConnectionString(string name = "Default");

        /// <summary>
        /// 获取指定键的配置值
        /// </summary>
        string GetValue(string key);

        /// <summary>
        /// 获取强类型配置节
        /// </summary>
        T GetSection<T>(string sectionName) where T : class, new();
    }
}
