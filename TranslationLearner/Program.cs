using Avalonia;
using System;

namespace TranslationLearner
{
    internal sealed class Program
    {
        // 初始化代码。在调用AppMain之前，不要使用任何Avalonia、第三方API或任何
        // SynchronizationContext依赖的代码，因为这些东西在AppMain被调用之前可能没有被初始化。
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        // Avalonia配置，不要删除；被AppBuilder使用
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
    }
}