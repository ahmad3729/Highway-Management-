using Microsoft.Data.Sqlite;

namespace HighwayManagementSystem;

// Simple SQLite helper - creates database file and tables automatically
public static class DatabaseHelper
{
    private static string dbFolder = Path.Combine(Application.StartupPath, "Database");
    private static string dbFile = Path.Combine(dbFolder, "highway.db");
    private static string connectionString = "Data Source=" + dbFile;

    // Create database tables and migrate old data if needed
    public static void CreateDatabase()
    {
        if (!Directory.Exists(dbFolder))
            Directory.CreateDirectory(dbFolder);

        using SqliteConnection conn = new SqliteConnection(connectionString);
        conn.Open();

        // Table 1 - VehicleRecords (vehicle entries at toll)
        string sqlVehicleRecords = @"CREATE TABLE IF NOT EXISTS VehicleRecords (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            VehicleNumber TEXT NOT NULL,
            DriverName TEXT NOT NULL,
            VehicleType TEXT NOT NULL,
            TollAmount REAL NOT NULL,
            EntryDate TEXT NOT NULL
        )";

        using (SqliteCommand cmd = new SqliteCommand(sqlVehicleRecords, conn))
        {
            cmd.ExecuteNonQuery();
        }

        // Table 2 - VehicleCategories (vehicle type and toll rate)
        string sqlCategories = @"CREATE TABLE IF NOT EXISTS VehicleCategories (
            CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
            VehicleType TEXT NOT NULL,
            TollRate REAL NOT NULL
        )";

        using (SqliteCommand cmd = new SqliteCommand(sqlCategories, conn))
        {
            cmd.ExecuteNonQuery();
        }

        // Copy data from old HighwayRecords table if it exists
        MigrateOldHighwayRecords(conn);

        // Remove old Toll Pass table (no longer used)
        string dropTollPass = "DROP TABLE IF EXISTS TollPass";
        using (SqliteCommand cmd = new SqliteCommand(dropTollPass, conn))
        {
            cmd.ExecuteNonQuery();
        }

        // Add sample categories if table is empty
        SeedDefaultCategories(conn);
    }

    // Move records from old HighwayRecords table into VehicleRecords
    private static void MigrateOldHighwayRecords(SqliteConnection conn)
    {
        try
        {
            string checkOld = "SELECT name FROM sqlite_master WHERE type='table' AND name='HighwayRecords'";
            using SqliteCommand checkCmd = new SqliteCommand(checkOld, conn);
            object? found = checkCmd.ExecuteScalar();
            if (found == null) return;

            string copySql = @"INSERT INTO VehicleRecords (VehicleNumber, DriverName, VehicleType, TollAmount, EntryDate)
                               SELECT VehicleNumber, DriverName, VehicleType, TollAmount, EntryDate FROM HighwayRecords";
            using SqliteCommand copyCmd = new SqliteCommand(copySql, conn);
            copyCmd.ExecuteNonQuery();

            string dropOld = "DROP TABLE HighwayRecords";
            using SqliteCommand dropCmd = new SqliteCommand(dropOld, conn);
            dropCmd.ExecuteNonQuery();
        }
        catch
        {
            // Old table may not exist - safe to ignore
        }
    }

    // Insert example categories for first-time use
    private static void SeedDefaultCategories(SqliteConnection conn)
    {
        string countSql = "SELECT COUNT(*) FROM VehicleCategories";
        using SqliteCommand countCmd = new SqliteCommand(countSql, conn);
        int count = Convert.ToInt32(countCmd.ExecuteScalar());
        if (count > 0) return;

        string insertSql = "INSERT INTO VehicleCategories (VehicleType, TollRate) VALUES (@vtype, @rate)";

        void AddCategory(string type, double rate)
        {
            using SqliteCommand cmd = new SqliteCommand(insertSql, conn);
            cmd.Parameters.AddWithValue("@vtype", type);
            cmd.Parameters.AddWithValue("@rate", rate);
            cmd.ExecuteNonQuery();
        }

        AddCategory("Car", 500);
        AddCategory("Bus", 1500);
        AddCategory("Truck", 2500);
        AddCategory("Bike", 200);
    }

    // Returns an open SQLite connection for CRUD operations
    public static SqliteConnection GetConnection()
    {
        if (!Directory.Exists(dbFolder))
            Directory.CreateDirectory(dbFolder);

        SqliteConnection conn = new SqliteConnection(connectionString);
        conn.Open();
        return conn;
    }
}
