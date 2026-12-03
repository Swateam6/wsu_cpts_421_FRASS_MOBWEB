namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

using Microsoft.Maui.Controls;
using MOBWEB_TEST.Models;
using MOBWEB_TEST.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

public partial class FormerOutTreeDefects : ContentPage
{
    private readonly ObservableCollection<Defects> _currentTreeDefects = new();
    private readonly List<Tree> _formerOutTrees = new();
    private bool _isAddingDefect = false;

    public FormerOutTreeDefects()
    {
        InitializeComponent();
        BindableLayout.SetItemsSource(DefectsListLayout, _currentTreeDefects);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTreePicker();
    }

    private void LoadTreePicker()
    {
        TreeNumberPicker.Items.Clear();
        _formerOutTrees.Clear();

        if (DataService.CurrentPlot?.TreeList != null)
        {
            var matchingTrees = DataService.CurrentPlot.TreeList
                .Where(t => t.IsFormerOutTree)
                .ToList();

            foreach (var tree in matchingTrees)
            {
                _formerOutTrees.Add(tree);
                TreeNumberPicker.Items.Add($"Tree #{tree.RotationNumber} - {tree.Species} ({tree.Dbh}\") [Former OUT]");
            }
        }

        if (_formerOutTrees.Count > 0)
        {
            int activeIndex = _formerOutTrees.IndexOf(DataService.CurrentTree);
            TreeNumberPicker.SelectedIndex = activeIndex >= 0 ? activeIndex : 0; // triggers OnTreeSelected -> RefreshCurrentTreeDefects
        }
        else
        {
            TreeNumberPicker.Title = "No former OUT trees in plot";
            RefreshCurrentTreeDefects();
        }
    }

    private void OnTreeSelected(object sender, EventArgs e)
    {
        int index = TreeNumberPicker.SelectedIndex;
        if (index < 0 || index >= _formerOutTrees.Count)
            return;

        DataService.SelectTreeByFormerOutIndex(index);
        RefreshCurrentTreeDefects();
    }

    private void RefreshCurrentTreeDefects()
    {
        _currentTreeDefects.Clear();

        int index = TreeNumberPicker.SelectedIndex;
        if (index >= 0 && index < _formerOutTrees.Count)
        {
            var selectedTree = _formerOutTrees[index];
            if (selectedTree?.DefectList != null)
            {
                foreach (var defect in selectedTree.DefectList)
                {
                    _currentTreeDefects.Add(defect);
                }
            }
        }

        EmptyDefectsLabel.IsVisible = _currentTreeDefects.Count == 0;
    }

    private async void OnAddDefectClicked(object sender, EventArgs e)
    {
        if (_isAddingDefect) return;
        _isAddingDefect = true;

        try
        {
            int index = TreeNumberPicker.SelectedIndex;
            if (index < 0 || index >= _formerOutTrees.Count)
            {
                await DisplayAlert("Validation", "Please select a converted tree.", "OK");
                return;
            }

            string? defectType = DefectTypeEntry.Text?.Trim();
            if (string.IsNullOrWhiteSpace(defectType))
            {
                await DisplayAlert("Validation", "Please enter a defect type.", "OK");
                DefectTypeEntry.Focus();
                return;
            }

            if (!double.TryParse(TopAngleEntry.Text?.Trim(), out double topAngle))
            {
                await DisplayAlert("Validation", "Please enter a valid top angle in degrees.", "OK");
                TopAngleEntry.Focus();
                return;
            }

            if (!double.TryParse(BottomAngleEntry.Text?.Trim(), out double bottomAngle))
            {
                await DisplayAlert("Validation", "Please enter a valid bottom angle in degrees.", "OK");
                BottomAngleEntry.Focus();
                return;
            }

            var selectedTree = _formerOutTrees[index];
            if (selectedTree == null) return;

            if (selectedTree.distance <= 0)
            {
                await DisplayAlert("Missing Distance", "Please log height and distance for this converted tree first.", "OK");
                return;
            }

            if (selectedTree.DefectList == null)
            {
                selectedTree.DefectList = new ObservableCollection<Defects>();
            }

            double topRad = topAngle * Math.PI / 180.0;
            double botRad = bottomAngle * Math.PI / 180.0;
            double calcHeight = Math.Max(0, (selectedTree.distance * Math.Tan(topRad)) - (selectedTree.distance * Math.Tan(botRad)));

            bool isDuplicate = selectedTree.DefectList.Any(d =>
                string.Equals(d.Description, defectType, StringComparison.OrdinalIgnoreCase) &&
                Math.Abs(d.CalculatedHeight - calcHeight) < 0.01);

            if (isDuplicate) return;

            var newDefect = new Defects
            {
                treeID = selectedTree.Id,
                ID = selectedTree.Id,
                Description = defectType,
                RotationNumber = selectedTree.RotationNumber,
                CalculatedHeight = calcHeight,
            };

            selectedTree.DefectList.Add(newDefect);
            RefreshCurrentTreeDefects();

            DefectTypeEntry.Text = string.Empty;
            TopAngleEntry.Text = string.Empty;
            BottomAngleEntry.Text = string.Empty;
        }
        finally
        {
            _isAddingDefect = false;
        }
    }

    private async void OnDoneRecordingClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SummaryScreen");
    }
}