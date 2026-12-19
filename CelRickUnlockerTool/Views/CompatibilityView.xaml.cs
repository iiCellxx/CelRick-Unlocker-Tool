using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CelRickUnlockerTool.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CelRickUnlockerTool.Views
{
    public partial class CompatibilityView : UserControl
    {
        private readonly ICompatibilityService _compat;

        public CompatibilityView()
        {
            InitializeComponent();
            _compat = App.Services.GetRequiredService<ICompatibilityService>();

            BrandCombo.ItemsSource = _compat.GetSupportedBrands();
            ProfileGrid.ItemsSource = _compat.GetAllProfiles();
        }

        private void BrandCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ModelCombo.ItemsSource = null;
            ModelCombo.SelectedItem = null;
            UnlockInfo.Text = string.Empty;

            if (BrandCombo.SelectedItem is string brand)
            {
                var models = _compat.GetProfilesByBrand(brand)
                    .Select(p => p.Model)
                    .OrderBy(m => m)
                    .ToList();
                ModelCombo.ItemsSource = models;
            }
        }

        private void ModelCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BrandCombo.SelectedItem is not string brand || ModelCombo.SelectedItem is not string model)
                return;

            var profile = _compat.FindProfile(brand, model);
            if (profile == null)
            {
                UnlockInfo.Text = "No compatibility data for this model.";
                return;
            }

            var ops = string.Join(", ", profile.SupportedOperations);
            UnlockInfo.Text =
                $"Brand: {profile.Brand}\n" +
                $"Model: {profile.Model}\n" +
                $"Android: {profile.AndroidVersion}\n" +
                $"Chipset: {profile.Chipset}\n" +
                $"Connection Modes: {string.Join(", ", profile.SupportedConnectionModes)}\n" +
                $"Supported Operations: {ops}\n" +
                $"Unlockable: {(profile.IsUnlockable ? "Yes" : "No")}\n" +
                $"ADB Reset: {(profile.SupportsAdbReset ? "Yes" : "No")} | Fastboot Reset: {(profile.SupportsFastbootReset ? "Yes" : "No")}\n\n" +
                $"Guidance: {profile.FrpGuidanceNotes}\n" +
                (profile.KnownLimitations.Count > 0
                    ? $"Limitations: {string.Join("; ", profile.KnownLimitations)}"
                    : "");
        }
    }
}
