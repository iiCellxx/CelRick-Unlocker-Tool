using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class DriverManagementViewModel : ObservableObject
    {
        private readonly IDriverService _driverService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private string _statusText = "Click Check Drivers to begin.";

        [ObservableProperty]
        private string _recommendations = string.Empty;

        [ObservableProperty]
        private bool _adbDriverPresent;

        [ObservableProperty]
        private bool _fastbootDriverPresent;

        public ObservableCollection<DriverSourceItem> Sources { get; } = new();

        public DriverManagementViewModel(IDriverService driverService, ILoggingService logger)
        {
            _driverService = driverService;
            _logger = logger;

            foreach (var (name, url, notes) in _driverService.GetOfficialDriverSources())
            {
                Sources.Add(new DriverSourceItem(name, url, notes));
            }
        }

        [RelayCommand]
        private async Task CheckDriversAsync()
        {
            try
            {
                var status = await _driverService.CheckDriversAsync();
                AdbDriverPresent = status.AdbDriverPresent;
                FastbootDriverPresent = status.FastbootDriverPresent;
                StatusText = status.Message;

                var recs = string.Join(Environment.NewLine, status.Recommendations);
                Recommendations = string.IsNullOrEmpty(recs) ? "No additional recommendations." : recs;
            }
            catch (Exception ex)
            {
                StatusText = "Driver check failed.";
                Recommendations = ex.Message;
                _logger.Error("Driver check failed", ex);
            }
        }
    }

    public class DriverSourceItem
    {
        public string Name { get; }
        public string Url { get; }
        public string Notes { get; }

        public DriverSourceItem(string name, string url, string notes)
        {
            Name = name;
            Url = url;
            Notes = notes;
        }

        public ICommand DownloadCommand => new RelayCommand(() =>
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = Url,
                    UseShellExecute = true
                });
            }
            catch
            {
                // Download page open failure is non-fatal
            }
        });
    }
}
