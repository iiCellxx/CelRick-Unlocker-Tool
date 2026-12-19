using System.Windows;
using CelRickUnlockerTool.Services;
using CelRickUnlockerTool.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CelRickUnlockerTool
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var vm = App.Services.GetRequiredService<MainViewModel>();
            DataContext = vm;

            // Start device monitoring
            var detection = App.Services.GetRequiredService<IDeviceDetectionService>();
            _ = detection.StartMonitoringAsync();
        }
    }
}
