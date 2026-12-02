-- Drop tables in reverse order of inheritance to avoid constraint conflicts
DROP TABLE IF EXISTS [defect_data];
DROP TABLE IF EXISTS [out_tree_data];
DROP TABLE IF EXISTS [tree_data];
DROP TABLE IF EXISTS [plot_data];
DROP TABLE IF EXISTS [stand_data];
DROP TABLE IF EXISTS [parcel_data];
DROP TABLE IF EXISTS [user_data];


-- 1. USER TABLE (The Top Level)
CREATE TABLE [user_data] (
    [id] INTEGER PRIMARY KEY
);

-- 2. PARCEL TABLE (Child of User)
CREATE TABLE [parcel_data] (
    [id] INTEGER PRIMARY KEY,
    [parent_user_id] INTEGER NOT NULL,
    [date_last_entry] DATETIME,
    [parcel_acres] REAL NOT NULL,
    CONSTRAINT [FK_parcel_user] FOREIGN KEY ([parent_user_id]) REFERENCES [user_data]([id]) ON DELETE CASCADE
);
-- 3. STAND TABLE (Child of Parcel)
CREATE TABLE [stand_data] (
    [id] INTEGER PRIMARY KEY,
    [parent_parcel_id] INTEGER NOT NULL,
    [date_last_entry] DATETIME NULL,
    [fvs_variant] TEXT NULL,
    [site_index] TEXT NULL,
    [habitat_type] TEXT NULL,
    [confirmed_habitat_fvs_code] INTEGER NULL,
    [habitat_notes] TEXT NULL,
    [acres] REAL NOT NULL,
    [stand_latitude] REAL NOT NULL,
    [stand_longitude] REAL NOT NULL,
    [stand_aspect(degrees)] REAL NOT NULL,
    [stand_slope(degrees)] REAL NOT NULL,
    [stand_elevation(ft)] REAL NOT NULL,
    [IsFixedPlot] INTEGER NOT NULL,
    CONSTRAINT [FK_stand_parcel] FOREIGN KEY ([parent_parcel_id]) REFERENCES [parcel_data]([id]) ON DELETE CASCADE
);

-- 4. PLOT TABLE (Child of Stand)
CREATE TABLE [plot_data] (
    [id] INTEGER PRIMARY KEY ,
    [parent_stand_id] INTEGER NOT NULL,
    [date_last_entry] DATETIME,
    [plot_latitude] REAL NOT NULL,
    [plot_longitude] REAL NOT NULL,
    [plot_aspect(degrees)] INTEGER NOT NULL,
    [plot_slope(degrees)] INTEGER NOT NULL,
    [plot_elevation(ft)] INTEGER NOT NULL,
    [plot_image_filepath] TEXT,
    [most_mesic_tree_species] TEXT,
    [most_mesic_bush_species] TEXT,
    [habitat_fvs_code] INTEGER NULL,
    [habitat_notes] TEXT NULL,
    [size] REAL NOT NULL,
    FOREIGN KEY([parent_stand_id]) REFERENCES [stand_data]([id]) ON DELETE CASCADE
);

-- 5. TREE TABLE (Child of Plot)
CREATE TABLE [tree_data] (
    [id] INTEGER PRIMARY KEY,
    [parent_plot_id] INTEGER NOT NULL,
    [date_last_entry] DATETIME,
    [tree_height(ft)] INTEGER NOT NULL,
    [tree_species] TEXT,
    [diameter_breast_height(in)] REAL NOT NULL,
    [stump_height(in)] REAL NOT NULL,
    [base_of_live_crown(ft)] REAL NOT NULL,
    [crown_ratio(%)] REAL NOT NULL,
    FOREIGN KEY([parent_plot_id]) REFERENCES [plot_data]([id]) ON DELETE CASCADE
);

CREATE INDEX [idx_tree_data_parent_plot_id] ON [tree_data]([parent_plot_id]);

-- 6. OUT TREE TABLE (Child of Plot)
CREATE TABLE [out_tree_data] (
    [id] INTEGER PRIMARY KEY ,
    [parent_plot_id] INTEGER NOT NULL,
    [species] TEXT,
    [dbh] REAL NOT NULL,
    FOREIGN KEY([parent_plot_id]) REFERENCES [plot_data]([id]) ON DELETE CASCADE
);

CREATE INDEX [idx_out_tree_parent_plot_id] ON [out_tree_data]([parent_plot_id]);

-- 7. DEFECT TABLE (Child of Tree and Plot)
CREATE TABLE [defect_data] (
    [id] INTEGER PRIMARY KEY,
    [parent_tree_id] INTEGER NOT NULL,
    [plot_id] INTEGER NOT NULL,
    [tree_rotation_number] INTEGER NOT NULL DEFAULT 0,
    [description] TEXT,
    [base_angle] REAL NOT NULL DEFAULT 0.0,
    [top_angle] REAL NOT NULL DEFAULT 0.0,
    [calculated_height] REAL NOT NULL DEFAULT 0.0,
    [top_height] REAL NOT NULL DEFAULT 0.0,
    [bottom_height] REAL NOT NULL DEFAULT 0.0,
    CONSTRAINT [FK_defect_tree] FOREIGN KEY ([parent_tree_id]) REFERENCES [tree_data]([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_defect_plot] FOREIGN KEY ([plot_id]) REFERENCES [plot_data]([id]) ON DELETE CASCADE
);