using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

public partial class TreeHeightEntryPage : ContentPage
{
    private double TopAngle;
    private double bottomAngle;
    private double crownBaseAngle;
    private double calculatedHeight;
    private double crownRad;
    private double crownHeight;
    private double crownRatio;
    private int _loadedPlotNumber = -1;

    private class PlotTreeOption
    {
        public int SortId { get; set; }
        public bool IsIn { get; set; }
        public string Label { get; set; }
        public Models.Tree InTree { get; set; }
        public Models.outtree OutTree { get; set; }
    }

    private List<PlotTreeOption> _plotTrees = new();

    public TreeHeightEntryPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        int currentPlotNumber = DataService.CurrentPlot?.PlotNumber ?? -1;
        if (currentPlotNumber != _loadedPlotNumber)
        {
            _loadedPlotNumber = currentPlotNumber;
            TopAngle = 0;
            bottomAngle = 0;
            crownBaseAngle = 0;
            calculatedHeight = 0;
            crownRad = 0;
            crownHeight = 0;
            crownRatio = 0;

            DataService.CurrentTree = null;
            DbhEntry.Text = string.Empty;
            DbhEntry.IsEnabled = true;
            SaveDbhOnlyButton.IsVisible = true;
            HeightAndDefectSection.IsVisible = false;

            PopulatePicker(-1);
        }
        else
        {
            int previousIndex = TreeNumberPicker.SelectedIndex;
            PopulatePicker(previousIndex);
        }
    }

    private void PopulatePicker(int preserveIndex = -1)
    {
        _plotTrees.Clear();
        TreeNumberPicker.Items.Clear();

        if (DataService.CurrentPlot?.TreeList != null)
        {
            foreach (var tree in DataService.CurrentPlot.TreeList)
            {
                int id = tree.RotationNumber > 0 ? tree.RotationNumber : tree.Id;
                string dbhStr = tree.Dbh > 0 ? $" ({tree.Dbh:F1}\")" : "";
                _plotTrees.Add(new PlotTreeOption
                {
                    SortId = id,
                    IsIn = true,
                    Label = $"Tree #{id} [IN] - {tree.Species}{dbhStr}",
                    InTree = tree
                });
            }
        }

        if (DataService.CurrentPlot?.outList != null)
        {
            foreach (var outTree in DataService.CurrentPlot.outList)
            {
                int id = outTree.RotationNumber > 0 ? outTree.RotationNumber : outTree.Id;
                string dbhStr = outTree.Dbh > 0 ? $" ({outTree.Dbh:F1}\")" : "";
                _plotTrees.Add(new PlotTreeOption
                {
                    SortId = id,
                    IsIn = false,
                    Label = $"Tree #{id} [OUT] - {outTree.Species}{dbhStr}",
                    OutTree = outTree
                });
            }
        }

        _plotTrees = _plotTrees.OrderBy(t => t.SortId).ToList();

        if (_plotTrees.Count == 0)
        {
            TreeNumberPicker.Title = "No trees found in this plot";
            HeightAndDefectSection.IsVisible = false;
            return;
        }

        foreach (var item in _plotTrees)
        {
            TreeNumberPicker.Items.Add(item.Label);
        }

        if (preserveIndex >= 0 && preserveIndex < _plotTrees.Count)
            TreeNumberPicker.SelectedIndex = preserveIndex;
        else
            TreeNumberPicker.SelectedIndex = 0;
    }

    private void OnTreeNumberSelected(object sender, EventArgs e)
    {
        int index = TreeNumberPicker.SelectedIndex;
        if (index < 0 || index >= _plotTrees.Count)
        {
            HeightAndDefectSection.IsVisible = false;
            return;
        }

        DistanceEntry.Text = string.Empty;
        TopAngleEntry.Text = string.Empty;
        CrownAngleEntry.Text = string.Empty;
        BottomAngleEntry.Text = string.Empty;
        StumpHeightEntry.Text = string.Empty;

        var selected = _plotTrees[index];

        if (selected.IsIn && selected.InTree != null)
        {
            DataService.CurrentTree = selected.InTree;
            bool hasSavedDbh = selected.InTree.Dbh > 0;

            DbhEntry.Text = hasSavedDbh ? selected.InTree.Dbh.ToString("F1") : string.Empty;
            DbhEntry.IsEnabled = !hasSavedDbh;
            SaveDbhOnlyButton.IsVisible = !hasSavedDbh;
            HeightAndDefectSection.IsVisible = hasSavedDbh;

            calculatedHeight = hasSavedDbh ? selected.InTree.Height : 0;
            crownHeight = hasSavedDbh ? selected.InTree.LiveCrownHeight : 0;
            crownRatio = hasSavedDbh ? (selected.InTree.CrownRatioPercent / 100.0) : 0;

            CalculatedHeightLabel.Text = calculatedHeight > 0
                ? $"Calculated Height: {calculatedHeight:F1} ft"
                : "Total Height: -- ft";
            CalculatedCrownLabel.Text = crownHeight > 0
                ? $"Live Crown: {crownHeight:F1} ft, Ratio: {selected.InTree.CrownRatioPercent:F0}%"
                : "Live Crown: -- ft (-- %)";
        }
        else if (!selected.IsIn && selected.OutTree != null)
        {
            bool hasSavedDbh = selected.OutTree.Dbh > 0;

            DbhEntry.Text = hasSavedDbh ? selected.OutTree.Dbh.ToString("F1") : string.Empty;
            DbhEntry.IsEnabled = !hasSavedDbh;
            SaveDbhOnlyButton.IsVisible = !hasSavedDbh;
            HeightAndDefectSection.IsVisible = false;
        }
    }

    private async void OnSaveDbhClicked(object sender, EventArgs e)
    {
        int index = TreeNumberPicker.SelectedIndex;
        if (index < 0 || index >= _plotTrees.Count)
        {
            await DisplayAlert("Select Tree", "Please select a tree first.", "OK");
            return;
        }

        if (!double.TryParse(DbhEntry.Text?.Trim(), out double dbh) || dbh <= 0)
        {
            await DisplayAlert("Invalid DBH", "Please enter a valid DBH greater than 0.", "OK");
            DbhEntry.Focus();
            return;
        }

        var selected = _plotTrees[index];
        if (selected.IsIn && selected.InTree != null)
        {
            if (selected.InTree.Dbh > 0)
                return;

            selected.InTree.Dbh = dbh;
            DbhEntry.IsEnabled = false;
            SaveDbhOnlyButton.IsVisible = false;
            HeightAndDefectSection.IsVisible = true;
            await DisplayAlert("Saved", $"DBH of {dbh:F1}\" assigned to Tree #{selected.SortId} [IN].", "OK");
        }
        else if (!selected.IsIn && selected.OutTree != null)
        {
            if (selected.OutTree.Dbh > 0)
                return;

            selected.OutTree.Dbh = dbh;
            DbhEntry.IsEnabled = false;
            SaveDbhOnlyButton.IsVisible = false;
            HeightAndDefectSection.IsVisible = false;
            await DisplayAlert("Saved", $"DBH of {dbh:F1}\" assigned to Tree #{selected.SortId} [OUT].", "OK");
        }

        PopulatePicker(index);
    }

    private async void OnCalculateHeightClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(TopAngleEntry.Text?.Trim(), out TopAngle))
        {
            await DisplayAlert("Validation", "Please enter a valid top angle.", "OK");
            TopAngleEntry.Focus();
            return;
        }
        if (!double.TryParse(BottomAngleEntry.Text?.Trim(), out bottomAngle))
        {
            await DisplayAlert("Validation", "Please enter a valid bottom angle.", "OK");
            BottomAngleEntry.Focus();
            return;
        }
        if (!double.TryParse(DistanceEntry.Text?.Trim(), out double distance) || distance <= 0)
        {
            await DisplayAlert("Validation", "Please enter a valid distance.", "OK");
            DistanceEntry.Focus();
            return;
        }
        if (!double.TryParse(CrownAngleEntry.Text?.Trim(), out crownBaseAngle))
        {
            await DisplayAlert("Validation", "Please enter a valid crown base angle.", "OK");
            CrownAngleEntry.Focus();
            return;
        }

        double topRad = TopAngle * (Math.PI / 180.0);
        double bottomRad = bottomAngle * (Math.PI / 180.0);
        double crownRad = crownBaseAngle * (Math.PI / 180.0);
        DataService.CurrentTree.distance = distance;

        calculatedHeight = distance * (Math.Tan(topRad) - Math.Tan(bottomRad));
        crownHeight = distance * (Math.Tan(topRad) - Math.Tan(crownRad));

        if (calculatedHeight < 0) calculatedHeight = 0;
        crownRatio = calculatedHeight > 0 ? (crownHeight / calculatedHeight) : 0;

        CalculatedHeightLabel.Text = $"Calculated Height: {calculatedHeight:F1} ft";
        CalculatedCrownLabel.Text = $"Live Crown: {crownHeight:F1} ft, Ratio: {crownRatio * 100:F0}%";
    }

    private async void OnDefectClickClicked(object sender, EventArgs e)
    {
        int index = TreeNumberPicker.SelectedIndex;
        if (index >= 0 && index < _plotTrees.Count && _plotTrees[index].IsIn)
        {
            DataService.CurrentTree = _plotTrees[index].InTree;
        }

        await Shell.Current.GoToAsync("DefectScreen");
    }

    private async void OnSaveHeightClicked(object sender, EventArgs e)
    {
        int index = TreeNumberPicker.SelectedIndex;
        if (index < 0 || index >= _plotTrees.Count || !_plotTrees[index].IsIn)
        {
            await DisplayAlert("Select IN Tree", "Please select an IN tree to log height for.", "OK");
            return;
        }

        var selectedTree = _plotTrees[index].InTree;
        if (selectedTree.Dbh <= 0)
        {
            await DisplayAlert("Missing DBH", "Please save a valid DBH first.", "OK");
            return;
        }

        double stumpHeightInches = 0.0;
        if (!string.IsNullOrWhiteSpace(StumpHeightEntry.Text))
        {
            if (!double.TryParse(StumpHeightEntry.Text.Trim(), out double stumpFeet) || stumpFeet < 0)
            {
                await DisplayAlert("Validation", "Please enter a valid stump height in feet.", "OK");
                StumpHeightEntry.Focus();
                return;
            }
            stumpHeightInches = stumpFeet * 12.0;
        }

        double bottomRad = bottomAngle * (Math.PI / 180.0);
        double baseOfLiveCrownFt = selectedTree.distance * (Math.Tan(crownRad) - Math.Tan(bottomRad));
        if (baseOfLiveCrownFt < 0) baseOfLiveCrownFt = 0;

        selectedTree.Height = calculatedHeight;
        selectedTree.StumpHeight = stumpHeightInches;
        selectedTree.BaseLiveCrown = baseOfLiveCrownFt;
        selectedTree.LiveCrownHeight = crownHeight;
        selectedTree.CrownRatioPercent = crownRatio * 100;
        selectedTree.IsComplete = true;

        await DisplayAlert("Saved", $"Height ({calculatedHeight:F1}') and Crown assigned to Tree #{_plotTrees[index].SortId}.", "OK");
        PopulatePicker(index);
    }
}