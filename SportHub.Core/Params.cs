namespace SportHub.Core;

public class Params
{
    /// <summary>
    /// 应用名
    /// </summary>
    public const string APP_KEY = "SportHub";

    /// <summary>
    /// Token私钥
    /// </summary>
    public const string TOKEN_KEY = "0B4F666981E2CE06F43F79C80B94DD18";

    /// <summary>
    /// AES私钥
    /// </summary>
    public const string AES_KEY = "4C4AA10AD9512C277DC77C902C17C8BA";

    /// <summary>
    /// 缓存地址
    /// </summary>
    public static string TempPath = AppDomain.CurrentDomain.BaseDirectory + "temp";

    /// <summary>
    /// Cookie地址
    /// </summary>
    public static string CookiesPath = AppDomain.CurrentDomain.BaseDirectory + "cookies";

    /// <summary>
    /// 存储地址
    /// </summary>
    public static string StoragePath = AppDomain.CurrentDomain.BaseDirectory + "storage";
}
