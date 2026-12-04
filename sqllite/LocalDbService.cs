using FRASS.HabitatTyping.FieldWorkflow;
using MOBWEB_TEST.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MOBWEB_TEST.Services;

namespace MOBWEB_TEST.sqllite
{
    public class LocalDbService
    {
        // Mobile-safe file extension
        private const string DB_NAME = "mobweb.sql";
        private readonly SQLiteAsyncConnection _connection;
        private bool _isInitialized = false;

        public LocalDbService()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
            _connection = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitAsync()
        {
            if (_isInitialized) return;

            // Creates all 7 tables if they do not already exist
            await _connection.CreateTableAsync<defect_data>();
            await _connection.CreateTableAsync<tree_data>();
            await _connection.CreateTableAsync<plot_data>();
            await _connection.CreateTableAsync<stand_data>();
            await _connection.CreateTableAsync<parcel_data>();
            await _connection.CreateTableAsync<user_data>();
            await _connection.CreateTableAsync<outtree_data>();
            await _connection.CreateTableAsync<cruise_data>();

            _isInitialized = true;
        }
        public async Task ResetIncrements()
        {
            // Check if the SQLite auto-increment table actually exists yet
            var sequenceTableExists = await _connection.ExecuteScalarAsync<int>(
                "SELECT count(*) FROM sqlite_master WHERE type='table' AND name='sqlite_sequence'");

            if (sequenceTableExists > 0)
            {
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='defect_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='tree_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='plot_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='stand_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='parcel_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='user_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='outtree_data'");
                await _connection.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name='cruise_data'");
            }
        }

        
        public string GetCurrentDatabasePath()
        {
            return Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
        }

        /// USER FUNCTIONS -----------------------------------
        public async Task<List<user_data>> GetAllUserDataAsync()
        {
            return await _connection.Table<user_data>().ToListAsync();
        }

        public async Task<user_data> GetUserDataByIdAsync(int id)
        {
            return await _connection.Table<user_data>().Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> AddUserDataAsync(user_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdateUserDataAsync(user_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeleteUserDataAsync(user_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// CRUISE FUNCTIONS -----------------------------------
        public async Task<string?> GetCurrentPackageIdAsync()
        {
            await InitAsync();
            return (await _connection.Table<cruise_data>().FirstOrDefaultAsync())?.ServerPackageId;
        }

        // True only if this package is recorded AND its stands and plots are actually in the tables
        // used for checking if user deleted the cruise data after importing it from the website
        public async Task<bool> IsPackageLoadedAsync(CruisePackage pkg)
        {
            await InitAsync();

            var cruise = await _connection.Table<cruise_data>().FirstOrDefaultAsync();
            if (cruise == null || cruise.ServerPackageId != pkg.PackageId) return false;

            int stands = await _connection.Table<stand_data>().CountAsync();
            int plots = await _connection.Table<plot_data>().CountAsync();

            // >= rather than ==, in case the cruiser has added rows since the import
            return stands >= pkg.Stands.Count && plots >= pkg.Stands.Sum(s => s.Plots.Count);
        }
        public async Task DeleteCruiseDataAsync(cruise_data data)
        {
            await _connection.DeleteAsync(data);
        }
        public async Task<bool> HasUnsentCruiseDataAsync()
        {
            await InitAsync();
            return await _connection.Table<tree_data>().CountAsync() > 0
                || await _connection.Table<outtree_data>().CountAsync() > 0
                || await _connection.Table<defect_data>().CountAsync() > 0;
        }
        public async Task<List<cruise_data>> GetAllCruiseDataAsync()
        {
            await InitAsync();
            return await _connection.Table<cruise_data>().ToListAsync();
        }
        public async Task<cruise_data?> GetCurrentCruiseAsync()
        {
            await InitAsync();
            return await _connection.Table<cruise_data>().FirstOrDefaultAsync();
        }
        public async Task<(bool Success, string Message)> ImportCruisePackageAsync(CruisePackage pkg)
        {
            await InitAsync();

            if (pkg.Design == null || !(pkg.Design.PlotSize > 0))
                return (false, "The cruise has no BAF or plot radius.");
            if (pkg.Stands.Count == 0 || pkg.Stands.Any(s => s.Plots.Count == 0))
                return (false, "The cruise has no stands, or a stand with no plots.");

            int.TryParse(await SecureStorage.Default.GetAsync("user_id"), out int userId);

            try
            {
                await _connection.RunInTransactionAsync(tran =>
                {
                    // children first; this is the "replace what's on the phone" step
                    tran.DeleteAll<defect_data>();
                    tran.DeleteAll<outtree_data>();
                    tran.DeleteAll<tree_data>();
                    tran.DeleteAll<plot_data>();
                    tran.DeleteAll<stand_data>();
                    tran.DeleteAll<parcel_data>();
                    tran.DeleteAll<cruise_data>();
                    tran.DeleteAll<user_data>();
                    tran.Execute("DELETE FROM sqlite_sequence");

                    if (userId > 0) tran.InsertOrReplace(new user_data { Id = userId });

                    var parcelIds = new Dictionary<string, int>();
                    foreach (var s in pkg.Stands)
                    {
                        int parcelId = 0;
                        if (s.Parcel != null)
                        {
                            string key = $"{s.Parcel.Table}:{s.Parcel.ObjectId}";
                            if (!parcelIds.TryGetValue(key, out parcelId))
                            {
                                var parcelRow = new parcel_data { parentUserId = userId, ParcelLabel = s.Parcel.Label ?? "" };
                                tran.Insert(parcelRow);
                                parcelIds[key] = parcelId = parcelRow.Id;
                            }
                        }

                        string? variant = s.Attr("fvs_variant", "variant");
                        var standRow = new stand_data
                        {
                            ParcelID = parcelId,
                            Acres = (float)s.Acres,
                            FvsVariant = variant?.Trim().Length == 2 ? variant.Trim().ToUpperInvariant() : string.Empty,
                            SiteIndex = s.Attr("site_index", "siteindex") ?? string.Empty,
                            HabitatType = s.Attr("habitat_type", "habitattype") ?? string.Empty,
                            StandName = s.Name,
                            SourceTable = s.SourceTable,
                            SourceObjectId = s.ObjectId,
                            PlotsPerAcre = s.PlotsPerAcre,
                            IsFixedPlot = pkg.Design.IsFixedPlot
                        };
                        tran.Insert(standRow);

                        foreach (var p in s.Plots.OrderBy(p => p.PlotNo))
                        {
                            var c = p.Geom?.Coordinates;   // [longitude, latitude]
                            if (c == null || c.Length < 2)
                                throw new InvalidOperationException($"{s.Name} has a plot without a location.");

                            tran.Insert(new plot_data
                            {
                                ParentStandId = standRow.Id,
                                PlotNumber = p.PlotNo,
                                Longitude = (float)c[0],
                                Latitude = (float)c[1],
                                PlannedLongitude = c[0],
                                PlannedLatitude = c[1],
                                size = pkg.Design.PlotSize,
                                IsFixedPlot = pkg.Design.IsFixedPlot,
                                PlannedSize = pkg.Design.PlotSize,
                                PlannedIsFixedPlot = pkg.Design.IsFixedPlot
                            });
                        }
                    }

                    tran.Insert(new cruise_data
                    {
                        ServerPackageId = pkg.PackageId,
                        CruiseName = pkg.CruiseName,
                        Notes = pkg.Notes ?? "",
                        IsFixedPlot = pkg.Design.IsFixedPlot,
                        PlotSize = pkg.Design.PlotSize,
                        MinDbh = pkg.Design.MinDbhIn ?? 0
                    });
                });

                return (true, $"Loaded \"{pkg.CruiseName}\": {pkg.Stands.Count} stand(s), {pkg.Stands.Sum(s => s.Plots.Count)} plot(s).");
            }
            catch (Exception ex)
            {
                // RunInTransaction rolls back, so the old data is untouched
                return (false, $"Import failed, your local data was not changed: {ex.Message}");
            }
        }

        // baf changes or plot radius changes will cause the plots to be re-tallied, so we need to know which plots have not yet been tallied
        public async Task<List<plot_data>> GetUntalliedPlotsForStandAsync(int standId)
        {
            await InitAsync();
            var tallied = (await _connection.QueryScalarsAsync<int>(
                "SELECT DISTINCT parent_plot_id FROM tree_data UNION SELECT DISTINCT plot_id FROM outtree_data")).ToHashSet();
            return (await GetPlotsForStandAsync(standId)).Where(p => !tallied.Contains(p.Id)).ToList();
        }

       
        public async Task ApplyPlotDesignAsync(int standId, bool isFixed, double size, IEnumerable<int> plotIds)
        {
            await InitAsync();
            var ids = plotIds.ToHashSet();
            await _connection.RunInTransactionAsync(tran =>
            {
                var stand = tran.Find<stand_data>(standId);
                if (stand != null)
                {
                    stand.IsFixedPlot = isFixed;      // the website importer reads the stand's flag first
                    tran.Update(stand);
                }
                foreach (var p in tran.Table<plot_data>().Where(p => p.ParentStandId == standId).ToList())
                {
                    if (!ids.Contains(p.Id)) continue;
                    p.size = size;
                    p.IsFixedPlot = isFixed;
                    tran.Update(p);
                }
            });
        }

        /// PARCEL FUNCTIONS -----------------------------------
        public async Task<List<parcel_data>> GetAllParcelDataAsync()
        {
            return await _connection.Table<parcel_data>().ToListAsync();
        }

        public async Task<parcel_data> GetParcelDataByIdAsync(int id)
        {
            return await _connection.Table<parcel_data>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<parcel_data>> GetParcelsinUser(int userID)
        {
            return await _connection.Table<parcel_data>()
                .Where(p => p.parentUserId == userID)
                .ToListAsync();
        }

        public async Task<int> AddParcelDataAsync(parcel_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdateParcelDataAsync(parcel_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeleteParcelDataAsync(parcel_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// STAND FUNCTIONS -----------------------------------
        public async Task<float> GetStandSizeByIdAsync(int standId)
        {
            await InitAsync();

            var standRecord = await _connection.Table<stand_data>()
                                               .Where(s => s.Id == standId)
                                               .FirstOrDefaultAsync();

            return standRecord?.Acres ?? 0f;
        }
        public async Task<List<stand_data>> GetAllStandDataAsync()
        {
            return await _connection.Table<stand_data>().ToListAsync();
        }

        public async Task<stand_data> GetStandDataByIdAsync(int standId) // Consolidated from GetStandByIdAsync
        {
            return await _connection.Table<stand_data>().Where(s => s.Id == standId).FirstOrDefaultAsync();
        }

        public async Task<List<stand_data>> GetStandsinParcels(int parcelID)
        {
            return await _connection.Table<stand_data>()
                .Where(s => s.ParcelID == parcelID)
                .ToListAsync();
        }

        public async Task<int> AddStandDataAsync(stand_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdateStandDataAsync(stand_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeleteStandDataAsync(stand_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// PLOT FUNCTIONS -----------------------------------
        public async Task<List<plot_data>> GetAllPlotDataAsync()
        {
            return await _connection.Table<plot_data>().ToListAsync();
        }

        public async Task<plot_data> GetPlotDataByIdAsync(int id)
        {
            return await _connection.Table<plot_data>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<plot_data>> GetPlotsForStandAsync(int standId)
        {
            return await _connection.Table<plot_data>()
                                    .Where(p => p.ParentStandId == standId)
                                    .ToListAsync();
        }

        public async Task<int> AddPlotDataAsync(plot_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdatePlotDataAsync(plot_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeletePlotDataAsync(plot_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// TREE FUNCTIONS -----------------------------------
        public async Task<List<tree_data>> GetAllTreeDataAsync()
        {
            return await _connection.Table<tree_data>().ToListAsync();
        }

        public async Task<tree_data> GetTreeDataByIdAsync(int id)
        {
            return await _connection.Table<tree_data>().Where(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<tree_data>> GetTreesInPlotsID(int plotID)
        {
            return await _connection.Table<tree_data>()
                .Where(t => t.parentPlotId == plotID)
                .ToListAsync();
        }

        public async Task<int> AddTreeDataAsync(tree_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdateTreeDataAsync(tree_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeleteTreeDataAsync(tree_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// DEFECT FUNCTIONS -----------------------------------
        public async Task<List<defect_data>> GetAllDefectDataAsync()
        {
            return await _connection.Table<defect_data>().ToListAsync();
        }

        public async Task<defect_data> GetDefectDataByIdAsync(int parentTreeID)
        {
            return await _connection.Table<defect_data>().Where(d => d.parentTreeId == parentTreeID).FirstOrDefaultAsync();
        }

        public async Task<int> AddDefectDataAsync(defect_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }

        public async Task UpdateDefectDataAsync(defect_data data)
        {
            await _connection.UpdateAsync(data);
        }

        public async Task DeleteDefectDataAsync(defect_data data)
        {
            await _connection.DeleteAsync(data);
        }

        /// OUT TREE FUNCTIONS (PLOT LEVEL AUDIT DATA) -------------------------
        public async Task<List<outtree_data>> GetAllOutTreeDataAsync()
        {
            return await _connection.Table<outtree_data>().ToListAsync();
        }

        public async Task<List<outtree_data>> GetOutTreesForPlotAsync(int plotID)
        {
            return await _connection.Table<outtree_data>()
                                    .Where(t => t.plot_id == plotID)
                                    .ToListAsync();
        }

        public async Task<int> AddOutTreeDataAsync(outtree_data data)
        {
            await _connection.InsertAsync(data);
            return data.Id;
        }
        public async Task DeleteOutDataAsync(outtree_data data)
        {
            await _connection.DeleteAsync(data);
        }


        public async Task<bool> SaveStandBatchAsync(Stand stand)
        {
            if (stand == null) return false;

            await InitAsync();

            try
            {
                await _connection.RunInTransactionAsync(tran =>
                {
                    int standId = stand.StandId;

                    // 1. Locate existing Stand in SQLite or insert if new
                    if (standId > 0)
                    {
                        var existingStand = tran.Find<stand_data>(standId);
                        if (existingStand != null)
                        {
                            existingStand.Acres = (float)stand.Acres;
                            ApplyStandHabitat(existingStand, stand.HabitatSelection);
                            tran.Update(existingStand);
                        }
                    }
                    else
                    {
                        var standRow = new stand_data
                        {
                            Acres = (float)stand.Acres,
                        };
                        ApplyStandHabitat(standRow, stand.HabitatSelection);
                        tran.Insert(standRow);
                        standId = standRow.Id;
                    }

                    // 2. Iterate directly over the stand's ObservableCollection<OutTree>
                    if (stand.PlotList != null)
                    {
                        
                        foreach (var plot in stand.PlotList)
                        {
                            int plotId = plot.PlotNumber;

                            // Locate the seeded/existing plot row in SQLite
                            var existingPlot = tran.Find<plot_data>(plotId);
                            if (existingPlot != null)
                            {

                                existingPlot.Slope = plot.Slope;
                                existingPlot.Aspect = plot.Aspect;

                                // PERSIST THE OVERRIDDEN GPS COORDINATES
                                existingPlot.Latitude = (float)plot.Latitude;
                                existingPlot.Longitude = (float)plot.Longitude;
                                existingPlot.plotTop = plot.topoGraphicPosition;
                                existingPlot.prep = plot.plotPrep;
                                existingPlot.elevation = plot.Elevation;
                                ApplyPlotHabitat(existingPlot, plot.HabitatRecord);

                                tran.Update(existingPlot);
                                plotId = existingPlot.Id;
                            }
                            else
                            {
                                var plotRow = new plot_data
                                {

                                    ParentStandId = standId,
                                    Slope = plot.Slope,
                                    Aspect = plot.Aspect,
                                    Latitude = (float)plot.Latitude,
                                    Longitude = (float)plot.Longitude,
                                    plotTop = plot.topoGraphicPosition,
                                    prep = plot.plotPrep,
                                    elevation = plot.Elevation


                                };
                                ApplyPlotHabitat(plotRow, plot.HabitatRecord);
                                plotId = plotRow.Id;
                                tran.Insert(plotRow);
                                
                            }
                            foreach (var outTree in plot.outList)
                            {
                                int rot = outTree.RotationNumber > 0 ? outTree.RotationNumber : outTree.Id;
                                var treeRow = new outtree_data
                                {
                                    Id = 0,
                                    plot_id = plotId, // Passes -1 through to the SQLite table
                                    species = outTree.Species,
                                    dbh = (float)outTree.Dbh,
                                    rotationNumber=rot,
                                };
                                tran.Insert(treeRow);

                            }

                            // 3. Save trees to THIS specific plot ID
                            if (plot.TreeList != null)
                            {
                                foreach (var tree in plot.TreeList)
                                {
                                    int rot = tree.RotationNumber > 0 ? tree.RotationNumber : tree.Id;
                                    var treeRow = new tree_data
                                    {
                                        Id = 0,
                                        parentPlotId = plotId,
                                        Species = tree.Species,
                                        DiameterBreastHeight = (float)tree.Dbh,
                                        rotationNumber = rot,
                                        Height = tree.Height,
                                        StumpHeight = (float)tree.StumpHeight,
                                        BaseOfLiveCrown = (float)tree.BaseLiveCrown,
                                        CrownRatio = (float)tree.CrownRatioPercent,
                                    };
                                    tran.Insert(treeRow);

                                    // 4. Save defects to THIS tree
                                    if (tree.DefectList != null)
                                    {
                                        foreach (var defect in tree.DefectList)
                                        {
                                            var defectRow = new defect_data
                                            {
                                                PlotId = plotId,
                                                parentTreeId = treeRow.Id,
                                                Description = defect.Description,
                                                CalculatedHeight = (float)defect.CalculatedHeight,
                                                TreeRotationNumber = rot,

                                            };
                                            tran.Insert(defectRow);
                                        }
                                    }
                                }
                            }
                        }
                    }
                });

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Copies the cruiser-confirmed stand habitat type onto its row. Leaves the row unchanged
        /// when the stand was not confirmed this session, so an earlier confirmation is kept.
        /// </summary>
        private static void ApplyStandHabitat(stand_data row, StandHabitatSelection? selection)
        {
            if (selection is null) return;

            row.ConfirmedHabitatFvsCode = selection.HabitatType.FvsCode;
            row.ConfirmedHabitatType = selection.HabitatType.Code;
            row.HabitatNotes = selection.FieldNotes;
        }

        /// <summary>
        /// Copies the cruiser-confirmed plot habitat type onto its row. Leaves the row unchanged
        /// when the plot was not confirmed this session, so an earlier confirmation is kept.
        /// </summary>
        private static void ApplyPlotHabitat(plot_data row, PlotHabitatRecord? record)
        {
            if (record is null) return;

            row.HabitatFvsCode = record.HabitatType.FvsCode;
            row.HabitatType = record.HabitatType.Code;
            row.HabitatNotes = record.FieldNotes;
        }







    }
}


        
          
            