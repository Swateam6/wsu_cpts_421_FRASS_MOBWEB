using FRASS.HabitatTyping.Catalog;
using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace MOBWEB_TEST.Services
{
    public static class ObjectExtensions
    {
        public static TTarget CopyMatchingProperties<TTarget>(this object source) where TTarget : new()
        {
            if (source == null) return default;

            var target = new TTarget();
            var sourceProps = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                    .Where(p => p.CanRead);
            var targetProps = typeof(TTarget).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                             .Where(p => p.CanWrite)
                                             .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

            foreach (var srcProp in sourceProps)
            {
                if (targetProps.TryGetValue(srcProp.Name, out var targetProp))
                {
                    if (targetProp.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                    {
                        targetProp.SetValue(target, srcProp.GetValue(source));
                    }
                }
            }

            return target;
        }
    }
    public static class DataService
    {
        public static Parcel CurrentParcel { get; set; } = new Parcel();
        public static Stand CurrentStand { get; set; } = new Stand();
        public static Plot CurrentPlot { get; set; } = new Plot();
        public static Tree CurrentTree { get; set; } = new Tree();
        public static Defects CurrentDefect { get; set; } = new Defects();
        public static outtree CurrentOut { get; set; } = new outtree();

        /// <summary>
        /// Saves or updates CurrentTree in CurrentPlot.TreeList without resetting it to a new object.
        /// </summary>
        /// 


        public static void SetActivePlot(int plotNumber)
        {
            // Find the pre-planned plot among your 174 centers
            var existingPlot = CurrentStand.PlotList.FirstOrDefault(p => p.PlotNumber == plotNumber);

            if (existingPlot != null)
            {
                CurrentPlot = existingPlot;

                // Ensure TreeList is instantiated so trees can be added
                if (CurrentPlot.TreeList == null)
                {
                    CurrentPlot.TreeList = new ObservableCollection<Tree>();
                }
            }

            StartNewTree();
        }
        public static void SaveTreeToPlot()
        {
            if (CurrentTree.Dbh > 0 || !string.IsNullOrEmpty(CurrentTree.Species) || CurrentTree.DefectList.Count > 0)
            {
                // If it is not already in the plot list, add it
                if (!CurrentPlot.TreeList.Contains(CurrentTree))
                {
                    CurrentPlot.TreeList.Add(CurrentTree);
                }
                // If it IS already in CurrentPlot.TreeList, changes made to CurrentTree
                // are already updated by reference!
            }
            // DO NOT call CurrentTree = new Tree() here so you can keep editing it!
        }

        /// <summary>
        /// Points CurrentTree directly to an existing tree in the list for editing.
        /// </summary>
        public static void SelectTreeForEditing(Tree tree)
        {
            if (tree != null)
            {
                CurrentTree = tree;
            }
        }

        /// <summary>
        /// Selects an existing tree by its 0-based index in CurrentPlot.TreeList.
        /// </summary>
        public static void SelectTreeByIndex(int index)
        {
            if (CurrentPlot.TreeList != null && index >= 0 && index < CurrentPlot.TreeList.Count)
            {
                CurrentTree = CurrentPlot.TreeList[index];
            }
        }

        /// <summary>
        /// Selects an existing tree by its 0-based index in CurrentPlot.TreeList as well as tracking incomplete status.
        /// </summary>

        public static void SelectTreeByCompletionIndex(int index)
        {
            if (CurrentPlot?.TreeList != null && index >= 0 && index < CurrentPlot.TreeList.Count)
            {
                var targetTree = CurrentPlot.TreeList[index];

                // Ensure we switch to a tree that still needs measurements completed
                if (!targetTree.IsComplete)
                {
                    CurrentTree = targetTree;
                }
            }
        }

        public static void SelectTreeByFormerOutIndex(int pickerIndex)
        {
            if (CurrentPlot?.TreeList == null) return;

            // Filter to the list shown in the picker
            var formerOutTrees = CurrentPlot.TreeList
                .Where(t => t.IsFormerOutTree && !t.IsComplete)
                .ToList();

            // Safely index into the filtered former out trees
            if (pickerIndex >= 0 && pickerIndex < formerOutTrees.Count)
            {
                CurrentTree = formerOutTrees[pickerIndex];
            }
        }

        /// <summary>
        /// Explicitly resets CurrentTree only when the cruiser decides to start a brand new tree.
        /// </summary>
        public static void StartNewTree()
        {
            CurrentTree = new Tree
            {
                Id = (CurrentPlot.TreeList?.Count ?? 0) + 1
            };
        }

        public static void SavePlotToStand()
        {
            if (CurrentPlot.TreeList.Count > 0 || CurrentPlot.Slope > 0 || CurrentPlot.Aspect > 0)
            {
                if (!CurrentStand.PlotList.Contains(CurrentPlot))
                {
                    CurrentStand.PlotList.Add(CurrentPlot);
                }
            }
            // DO NOT reset CurrentPlot until moving to a brand new plot
        }

        public static void StartNewPlot()
        {
            CurrentPlot = new Plot
            {
                PlotNumber = (CurrentStand.PlotList?.Count ?? 0) + 1
            };
            StartNewTree();
        }
        public static void SaveOutToPlot()
        {
            CurrentPlot.outList.Add(CurrentOut);
        }
        public static void newOut()
        {
            CurrentOut = new outtree
            {
                Id = (CurrentPlot.outList?.Count ?? 0) + 1
            };
        }
        public static void SaveDefectToTree()
        {
            if (!string.IsNullOrEmpty(CurrentDefect.Description) || CurrentDefect.BaseAngle != 0 || CurrentDefect.TopAngle != 0)
            {
                if (!CurrentTree.DefectList.Contains(CurrentDefect))
                {
                    CurrentTree.DefectList.Add(CurrentDefect);
                }
            }
            CurrentDefect = new Defects();
        }

        public static void SaveStandToParcel()
        {
            if (CurrentStand.PlotList.Count > 0)
            {
                if (!CurrentParcel.Stands.Contains(CurrentStand))
                {
                    CurrentParcel.Stands.Add(CurrentStand);
                }
            }
        }

        /// <summary>
        /// Records the cruiser-confirmed habitat type for a plot of the current stand.
        /// Held in memory; written to SQLite at stand closeout.
        /// </summary>
        /// <exception cref="ArgumentException">The habitat type is not in the IE catalog.</exception>
        public static PlotHabitatRecord SetPlotHabitat(Plot plot, FvsHabitatType habitatType, string? fieldNotes)
        {
            ArgumentNullException.ThrowIfNull(plot);

            plot.HabitatRecord = HabitatTypeFieldWorkflow.ConfirmPlot(plot.PlotNumber, habitatType, fieldNotes);

            if (!CurrentStand.PlotList.Contains(plot))
            {
                CurrentStand.PlotList.Add(plot);
            }

            return plot.HabitatRecord;
        }

        /// <summary>
        /// Records the cruiser-confirmed habitat type for the current stand.
        /// Held in memory; written to SQLite at stand closeout.
        /// </summary>
        /// <exception cref="ArgumentException">The habitat type is not in the IE catalog, or field notes are empty.</exception>
        public static StandHabitatSelection SetStandHabitat(FvsHabitatType habitatType, string fieldNotes)
        {
            CurrentStand.HabitatSelection = HabitatTypeFieldWorkflow.ConfirmStand(habitatType, fieldNotes);
            return CurrentStand.HabitatSelection;
        }

        public static void MarkTreeAsOut(Tree treeToMarkOut)
        {
            if (CurrentPlot?.TreeList == null || CurrentPlot?.outList == null || treeToMarkOut == null) return;

            // 1. Remove from active IN list
            CurrentPlot.TreeList.Remove(treeToMarkOut);

            // 2. Map properties to outtree model
            var outRecord = treeToMarkOut.CopyMatchingProperties<outtree>();

            // Reset or decouple the primary key so SQLite auto-increments cleanly in outtree_data
            outRecord.Id = 0;

            // 3. Add directly to outList and maintain sort order
            CurrentPlot.outList.Add(outRecord);
            var sortedOut = CurrentPlot.outList.OrderBy(t => t.Id).ToList();
            CurrentPlot.outList.Clear();
            foreach (var item in sortedOut)
            {
                CurrentPlot.outList.Add(item);
            }
        }

        public static int GetNextRotationNumber()
        {
            if (CurrentPlot == null) return 1;

            int maxIn = (CurrentPlot.TreeList != null && CurrentPlot.TreeList.Count > 0)
                ? CurrentPlot.TreeList.Max(t => t.RotationNumber)
                : 0;

            int maxOut = (CurrentPlot.outList != null && CurrentPlot.outList.Count > 0)
                ? CurrentPlot.outList.Max(o => o.RotationNumber)
                : 0;

            // Next chronological sweep position across all stems in the current plot
            return Math.Max(maxIn, maxOut) + 1;
        }

        public static void MarkOutAsIn(outtree treeToMarkIn)
        {
            if (CurrentPlot?.TreeList == null || CurrentPlot?.outList == null || treeToMarkIn == null) return;

            // 1. Capture the original sweep rotation number before removal
            int originalRotation = treeToMarkIn.RotationNumber > 0
                ? treeToMarkIn.RotationNumber
                : treeToMarkIn.Id;

            // 2. Remove from OUT list
            CurrentPlot.outList.Remove(treeToMarkIn);

            // 3. Map properties to Tree model
            var inRecord = treeToMarkIn.CopyMatchingProperties<Tree>();
            inRecord.Id = 0; // Let SQLite assign a fresh primary key in tree_data
            inRecord.IsComplete = false; // Mark incomplete so height/measurements are required
            inRecord.IsFormerOutTree = true; // Enables filtering for FormerOutTree screens

            // 4. Retain its true position in the 360° sweep
            inRecord.RotationNumber = originalRotation;

            // 5. Append to IN list
            CurrentPlot.TreeList.Add(inRecord);

            // 6. Select the newly added tree directly for height entry
            int targetIndex = CurrentPlot.TreeList.IndexOf(inRecord);
            SelectTreeByCompletionIndex(targetIndex);
        }
    }
}