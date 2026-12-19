using System.Windows;
using CelRickUnlockerTool.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CelRickUnlockerTool
{
    public partial class App : Application
    {
        public static ServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            Services = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Core Services
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<ILoggingService, LoggingService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<IDeviceDetectionService, DeviceDetectionService>();
            services.AddSingleton<ISamsungDetectionService, SamsungDetectionService>();
            services.AddSingleton<IAdbService, AdbService>();
            services.AddSingleton<IFastbootService, FastbootService>();
            services.AddSingleton<IDriverService, DriverService>();
            services.AddSingleton<ICompatibilityService, CompatibilityService>();
            services.AddSingleton<IOperationHistoryService, OperationHistoryService>();

            // ViewModels
            services.AddTransient<ViewModels.MainViewModel>();
            services.AddTransient<ViewModels.DashboardViewModel>();
            services.AddTransient<ViewModels.DeviceInfoViewModel>();
            services.AddTransient<ViewModels.FrpViewModel>();
            services.AddTransient<ViewModels.HardResetViewModel>();
            services.AddTransient<ViewModels.AdbToolsViewModel>();
            services.AddTransient<ViewModels.FastbootToolsViewModel>();
            services.AddTransient<ViewModels.DriverManagementViewModel>();
            services.AddTransient<ViewModels.CompatibilityViewModel>();
            services.AddTransient<ViewModels.LogsViewModel>();
            services.AddTransient<ViewModels.SettingsViewModel>();
            services.AddTransient<ViewModels.AboutViewModel>();
            services.AddTransient<ViewModels.BrandToolsViewModel>();
        }
    }
}
