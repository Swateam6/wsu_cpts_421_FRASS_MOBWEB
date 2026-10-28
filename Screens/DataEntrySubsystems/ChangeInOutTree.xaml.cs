namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using System;
using System.Collections.Generic;

public partial class ChangeInOutTree : ContentPage
{
    // Tracks wrapper objects combining IN trees and OUT trees for a single dropdown
    private readonly List<PlotTreeOption> _treeOptions = new();

    public ChangeInOutTree()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        PopulateTreePicker();
    }

    private void PopulateTreePicker()
    {
        TreePicker.Items.Clear();
        _treeOptions.Clear();
        ResetDisplay();

        // 1. Add all active IN trees
        if (DataService.CurrentPlot?.TreeList != null)
        {
            foreach (var inTree in DataService.CurrentPlot.TreeList)
            {
                var option = new PlotTreeOption
                {
                    IsOutTree = false,
                    InTreeRef = inTree,
                    DisplayText = $"[IN] Tree #{inTree.RotationNumber} - {inTree.Species} ({inTree.Dbh}\")"
                };
                _treeOptions.Add(option);
                TreePicker.Items.Add(option.DisplayText);
            }
        }

        // 2. Add all candidate OUT trees
        if (DataService.CurrentPlot?.outList != null)
        {
            foreach (var outTree in DataService.CurrentPlot.outList)
            {
                var option = new PlotTreeOption
                {
                    IsOutTree = true,
                    OutTreeRef = outTree,
                    DisplayText = $"[OUT] Tree #{outTree.Id} - {outTree.Species} ({outTree.Dbh}\")"
                };
                _treeOptions.Add(option);
                TreePicker.Items.Add(option.DisplayText);
            }
        }

        if (_treeOptions.Count == 0)
        {
            TreePicker.Title = "No trees found on this plot";
            return;
        }

        TreePicker.SelectedIndex = 0;
    }

    private void OnTreeSelected(object sender, EventArgs e)
    {
        int index = TreePicker.SelectedIndex;
        if (index < 0 || index >= _treeOptions.Count)
        {
            ResetDisplay();
            return;
        }

        var selected = _treeOptions[index];

        if (selected.IsOutTree)
        {
            var ot = selected.OutTreeRef;
            SelectedTreeHeaderLabel.Text = $"Candidate OUT Tree #{ot.Id}";
            BoundaryStatusLabel.Text = "Boundary Status: OUT";
            BoundaryStatusLabel.TextColor = PaletteColor("Magenta");
            TreeDetailsLabel.Text = $"Species: {ot.Species} | DBH: {ot.Dbh}\"";

            // Enable conversion to IN
            ConvertBoundaryButton.IsEnabled = true;
            ConvertBoundaryButton.Text = "Convert OUT Tree to IN Tree";
        }
        else
        {
            var it = selected.InTreeRef;
            SelectedTreeHeaderLabel.Text = $"Active IN Tree #{it.RotationNumber}";
            BoundaryStatusLabel.Text = it.IsFormerOutTree ? "Boundary Status: IN (Converted)" : "Boundary Status: IN";
            BoundaryStatusLabel.TextColor = PaletteColor("Primary");
            TreeDetailsLabel.Text = $"Species: {it.Species} | DBH: {it.Dbh}\" | Height: {it.Height:F1}'";

            // Tree is already IN
            ConvertBoundaryButton.IsEnabled = false;
            ConvertBoundaryButton.Text = "Already IN Plot";
        }
    }

    private async void OnConvertBoundaryClicked(object sender, EventArgs e)
    {
        int index = TreePicker.SelectedIndex;
        if (index < 0 || index >= _treeOptions.Count)
            return;

        var selected = _treeOptions[index];
        if (!selected.IsOutTree || selected.OutTreeRef == null)
            return;

        bool confirm = await DisplayAlert(
            "Confirm Conversion",
            $"Convert candidate tree #{selected.OutTreeRef.Id} ({selected.OutTreeRef.Species}) from OUT to IN?",
            "Yes",
            "Cancel"
        );

        if (!confirm) return;

        // Execute conversion logic (moves tree from outList to TreeList and flags IsFormerOutTree)
        DataService.MarkOutAsIn(selected.OutTreeRef);

        await DisplayAlert("Success", "Tree converted to IN. It has been assigned the next rotation number and marked for measurements.", "OK");

        // Refresh dropdown to reflect updated boundary states
        PopulateTreePicker();
    }

    private async void OnGoToMeasurementsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("FormerOutTreeMeasurements");
    }

    private void ResetDisplay()
    {
        SelectedTreeHeaderLabel.Text = "No tree selected";
        BoundaryStatusLabel.Text = "Boundary Status: --";
        BoundaryStatusLabel.TextColor = PaletteColor("Gray500");
        TreeDetailsLabel.Text = "Species: -- | DBH: --";
        ConvertBoundaryButton.IsEnabled = false;
    }

    private static Color PaletteColor(string key)
    {
        var resources = Microsoft.Maui.Controls.Application.Current?.Resources
            ?? throw new InvalidOperationException("Application resources are unavailable.");

        if (resources.TryGetValue(key, out var value) && value is Color color)
            return color;

        throw new InvalidOperationException($"Palette color '{key}' is not defined.");
    }

    private class PlotTreeOption
    {
        public bool IsOutTree { get; set; }
        public Tree InTreeRef { get; set; }
        public outtree OutTreeRef { get; set; }
        public string DisplayText { get; set; }
    }
}