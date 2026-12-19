using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CelRickUnlockerTool.Services;

namespace CelRickUnlockerTool.ViewModels
{
    public partial class LogsViewModel : ObservableObject
    {
        private readonly IOperationHistoryService _historyService;
        private readonly ILoggingService _logger;

        [ObservableProperty]
        private ObservableCollection<Models.OperationLog> _logs = new();

        [ObservableProperty]
        private string _searchQuery = string.Empty;

        [ObservableProperty]
        private string _operationFilter = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        public LogsViewModel(IOperationHistoryService historyService, ILoggingService logger)
        {
            _historyService = historyService;
            _logger = logger;
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            try
            {
                var logs = _historyService.Search(SearchQuery, string.IsNullOrWhiteSpace(OperationFilter) ? null : OperationFilter);
                Logs.Clear();
                foreach (var log in logs)
                    Logs.Add(log);
                StatusMessage = $"{Logs.Count} operation(s) found.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Failed to load history.";
                _logger.Error("Failed to load operation history", ex);
            }
        }

        [RelayCommand]
        private async Task SearchAsync()
        {
            await RefreshAsync();
        }

        [RelayCommand]
        private async Task ClearAsync()
        {
            var confirm = MessageBox.Show(
                "This will permanently delete all operation history. Continue?",
                "Clear History",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _historyService.Clear();
                Logs.Clear();
                StatusMessage = "History cleared.";
                _logger.Info("Operation history cleared by user.");
            }
            catch (Exception ex)
            {
                StatusMessage = "Failed to clear history.";
                _logger.Error("Failed to clear history", ex);
            }
        }

        [RelayCommand]
        private void ExportAsync()
        {
            try
            {
                var report = _historyService.ExportReport();
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"CelRick_ServiceReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                File.WriteAllText(path, report);
                StatusMessage = $"Report exported to: {path}";
                _logger.Info($"Service report exported to {path}");
            }
            catch (Exception ex)
            {
                StatusMessage = "Failed to export report.";
                _logger.Error("Failed to export service report", ex);
            }
        }
    }
}
