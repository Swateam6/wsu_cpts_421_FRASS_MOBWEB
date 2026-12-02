using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.Screens.DataEntrySubsystems;

public partial class FormerOutTreeMeasurements : ContentPage
{
    private double TopAngle;
    private double bottomAngle;
    private double crownTopAngle;
    private double calculatedHeight;
    private double crownRad;
    private double crownHeight;
    private double crownRatio;

    // Maps the Picker index to the actual index inside CurrentPlot.TreeList
    private readonly List<int> incompleteTreeIndices = new();

    public FormerOutTreeMeasurements()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        PopulatePicker();
    }

    private void PopulatePicker()
    {
        TreeNumberPicker.Items.Clear();
        incompleteTreeIndices.Clear();

        if (DataService.CurrentPlot?.TreeList == null || DataService.CurrentPlot.TreeList.Count == 0)
        {
            TreeNumberPicker.Title = "No trees found in this plot";
            return;
        }

        // Only include trees that are pending completion (IsComplete == false)
        for (int i = 0; i < DataService.CurrentPlot.TreeList.Count; i++)
        {
            var tree = DataService.CurrentPlot.TreeList[i];
            if (!tree.IsComplete)
            {
                incompleteTreeIndices.Add(i);
                TreeNumberPicker.Items.Add($"Tree #{tree.Id} - {tree.Species} ({tree.Dbh}\")");
            }
        }

        if (incompleteTreeIndices.Count == 0)
        {
            TreeNumberPicker.Title = "All trees are completed";
            return;
        }

        // Default to the first incomplete tree
        TreeNumberPicker.SelectedIndex = 0;
    }

    private void OnTreeNumberSelected(object sender, EventArgs e)
    {
        int pickerIndex = TreeNumberPicker.SelectedIndex;
        if (pickerIndex < 0 || pickerIndex >= incompleteTreeIndices.Count)
            return;

        int actualTreeIndex = incompleteTreeIndices[pickerIndex];

        // Use the method to set CurrentTree to the selected incomplete tree
        DataService.SelectTreeByCompletionIndex(actualTreeIndex);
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
        if (!double.TryParse(CrownAngleEntry.Text?.Trim(), out crownTopAngle))
        {
            await DisplayAlert("Validation", "Please enter a valid crown base angle.", "OK");
            CrownAngleEntry.Focus();
            return;
        }
        DataService.CurrentTree.distance = distance;
        double topRad = TopAngle * (Math.PI / 180.0);
        double bottomRad = bottomAngle * (Math.PI / 180.0);
        crownRad = crownTopAngle * (Math.PI / 180.0);

        calculatedHeight = distance * (Math.Tan(topRad) - Math.Tan(bottomRad));
        crownHeight = distance * (Math.Tan(crownRad) - Math.Tan(bottomRad));

        if (calculatedHeight < 0) calculatedHeight = 0;
        crownRatio = calculatedHeight > 0 ? (crownHeight / calculatedHeight) : 0;

        CalculatedHeightLabel.Text = $"Calculated Height: {calculatedHeight:F1} ft";
        CalculatedCrownLabel.Text = $"Live Crown: {crownHeight:F1} ft, Ratio: {crownRatio * 100:F0}%";
    }

    private async void OnSaveHeightClicked(object sender, EventArgs e)
    {
        int pickerIndex = TreeNumberPicker.SelectedIndex;
        if (pickerIndex < 0 || pickerIndex >= incompleteTreeIndices.Count || DataService.CurrentPlot?.TreeList == null)
        {
            await DisplayAlert("Select Tree", "Please select an incomplete tree to log height for.", "OK");
            return;
        }

        // Parse Stump Height (entered in feet -> converted to inches for stump_height(in))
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

        int actualTreeIndex = incompleteTreeIndices[pickerIndex];
        var selectedTree = DataService.CurrentPlot.TreeList[actualTreeIndex];

        // Base of live crown (ft) = distance * (tan(crownBaseAngle) - tan(bottomAngle))
        double bottomRad = bottomAngle * (Math.PI / 180.0);
        double baseOfLiveCrownFt = selectedTree.distance * (Math.Tan(crownRad) - Math.Tan(bottomRad));
        if (baseOfLiveCrownFt < 0) baseOfLiveCrownFt = 0;

        // Update tree metrics
        selectedTree.Height = calculatedHeight;
        selectedTree.StumpHeight = stumpHeightInches;
        selectedTree.BaseLiveCrown = baseOfLiveCrownFt;
        selectedTree.LiveCrownHeight = crownHeight;
        selectedTree.CrownRatioPercent = crownRatio * 100;
        selectedTree.IsComplete = true;

        if (DataService.CurrentTree != null)
        {
            DataService.CurrentTree.IsComplete = true;
        }

        await DisplayAlert("Saved", $"Height of {calculatedHeight:F1}' assigned to Tree #{selectedTree.Id}.", "OK");

        // Clear input entries for the next measurement
        DistanceEntry.Text = string.Empty;
        TopAngleEntry.Text = string.Empty;
        CrownAngleEntry.Text = string.Empty;
        BottomAngleEntry.Text = string.Empty;
        StumpHeightEntry.Text = string.Empty;
        CalculatedHeightLabel.Text = "Total Height: -- ft";
        CalculatedCrownLabel.Text = "Live Crown: -- ft (-- %)";

        // Refresh the picker so the completed tree is removed from the dropdown
        PopulatePicker();
    }

    private async void OnDefectClickClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("FormerTreeOutDefects");
    }
}