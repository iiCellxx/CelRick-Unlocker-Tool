using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using CelRickUnlockerTool.Services;
using CelRickUnlockerTool.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace CelRickUnlockerTool
{
    public partial class MainWindow : Window
    {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public MainWindow()
        {
            InitializeComponent();

            var vm = App.Services.GetRequiredService<MainViewModel>();
            DataContext = vm;

            // Start device monitoring
            var detection = App.Services.GetRequiredService<IDeviceDetectionService>();
            _ = detection.StartMonitoringAsync();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            // Dark native title bar (Windows 10 20H1+ / Windows 11). Silently ignored elsewhere.
            try
            {
                var hwnd = new WindowInteropHelper(this).Handle;
                int useDark = 1;
                if (DwmSetWindowAttribute(hwnd, 20, ref useDark, sizeof(int)) != 0)
                    DwmSetWindowAttribute(hwnd, 19, ref useDark, sizeof(int));
            }
            catch
            {
                // Cosmetic only
            }
        }
    }
}
