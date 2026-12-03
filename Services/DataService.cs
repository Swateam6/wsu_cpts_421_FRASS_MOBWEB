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

        public static void SetActivePlot(int plotNumber)
        {
            var existingPlot = CurrentStand.PlotList.FirstOrDefault(p => p.PlotNumber == plotNumber);

            if (existingPlot != null)
            {
                CurrentPlot = existingPlot;
            }
            else
            {
                CurrentPlot = new Plot
                {
                    PlotNumber = plotNumber,
                    TreeList = new ObservableCollection<Tree>(),
                    outList = new ObservableCollection<outtree>()
                };
                CurrentStand.PlotList.Add(CurrentPlot);
            }

            if (CurrentPlot.TreeList == null)
            {
                CurrentPlot.TreeList = new ObservableCollection<Tree>();
            }

            if (CurrentPlot.outList == null)
            {
                CurrentPlot.outList = new ObservableCollection<outtree>();
            }

            StartNewTree();
            newOut();
        }

        public static void SaveTreeToPlot()
        {
            if (CurrentTree.Dbh > 0 || !string.IsNullOrEmpty(CurrentTree.Species) || CurrentTree.DefectList.Count > 0)
            {
                if (!CurrentPlot.TreeList.Contains(CurrentTree))
                {
                    CurrentPlot.TreeList.Add(CurrentTree);
                }
            }
        }

        public static void SelectTreeForEditing(Tree tree)
        {
            if (tree != null)
            {
                CurrentTree = tree;
            }
        }

        public static void SelectTreeByIndex(int index)
        {
            if (CurrentPlot.TreeList != null && index >= 0 && index < CurrentPlot.TreeList.Count)
            {
                CurrentTree = CurrentPlot.TreeList[index];
            }
        }

        public static void SelectTreeByCompletionIndex(int index)
        {
            if (CurrentPlot?.TreeList != null && index >= 0 && index < CurrentPlot.TreeList.Count)
            {
                var targetTree = CurrentPlot.TreeList[index];
                if (!targetTree.IsComplete)
                {
                    CurrentTree = targetTree;
                }
            }
        }

        public static void SelectTreeByFormerOutIndex(int pickerIndex)
        {
            if (CurrentPlot?.TreeList == null) return;

            var formerOutTrees = CurrentPlot.TreeList
                .Where(t => t.IsFormerOutTree)
                .ToList();

            if (pickerIndex >= 0 && pickerIndex < formerOutTrees.Count)
            {
                CurrentTree = formerOutTrees[pickerIndex];
            }
        }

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
        }

        public static void StartNewPlot()
        {
            CurrentPlot = new Plot
            {
                PlotNumber = (CurrentStand.PlotList?.Count ?? 0) + 1,
                TreeList = new ObservableCollection<Tree>(),
                outList = new ObservableCollection<outtree>()
            };
            StartNewTree();
            newOut();
        }

        public static void SaveOutToPlot()
        {
            if (CurrentPlot.outList == null)
            {
                CurrentPlot.outList = new ObservableCollection<outtree>();
            }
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

        public static StandHabitatSelection SetStandHabitat(FvsHabitatType habitatType, string? fieldNotes)
        {
            CurrentStand.HabitatSelection = HabitatTypeFieldWorkflow.ConfirmStand(habitatType, fieldNotes);
            return CurrentStand.HabitatSelection;
        }

        public static void MarkTreeAsOut(Tree treeToMarkOut)
        {
            if (CurrentPlot?.TreeList == null || CurrentPlot?.outList == null || treeToMarkOut == null) return;

            CurrentPlot.TreeList.Remove(treeToMarkOut);

            var outRecord = treeToMarkOut.CopyMatchingProperties<outtree>();
            outRecord.Id = 0;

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

            return Math.Max(maxIn, maxOut) + 1;
        }

        public static void MarkOutAsIn(outtree treeToMarkIn)
        {
            if (CurrentPlot?.TreeList == null || CurrentPlot?.outList == null || treeToMarkIn == null) return;

            int originalRotation = treeToMarkIn.RotationNumber > 0
                ? treeToMarkIn.RotationNumber
                : treeToMarkIn.Id;

            CurrentPlot.outList.Remove(treeToMarkIn);

            var inRecord = treeToMarkIn.CopyMatchingProperties<Tree>();
            inRecord.Id = 0;
            inRecord.plotID = CurrentPlot.PlotNumber;
            inRecord.IsComplete = false;
            inRecord.IsFormerOutTree = true;
            inRecord.RotationNumber = originalRotation;

            CurrentPlot.TreeList.Add(inRecord);

            int targetIndex = CurrentPlot.TreeList.IndexOf(inRecord);
            SelectTreeByCompletionIndex(targetIndex);
        }
    }
}