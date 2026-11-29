using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace CalendarOfEvent_Kelompok5
{
    /// <summary>
    /// Helper untuk mengelola koneksi SQLite dan inisialisasi database otomatis.
    /// </summary>
    public static class DatabaseHelper
    {
        private static string? _cachedDbPath;

        public static string GetDatabasePath()
        {
            if (!string.IsNullOrEmpty(_cachedDbPath))
                return _cachedDbPath;

            // Cari root repository/solution agar file .db tersimpan rapi di folder database/
            string? dir = AppDomain.CurrentDomain.BaseDirectory;
            string? repoRoot = null;

            while (!string.IsNullOrEmpty(dir))
            {
                if (File.Exists(Path.Combine(dir, "CalendarOfEvent_Kelompok5.sln")))
                {
                    repoRoot = dir;
                    break;
                }
                dir = Directory.GetParent(dir)?.FullName;
            }

            string targetDir = repoRoot != null
                ? Path.Combine(repoRoot, "database")
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "database");

            Directory.CreateDirectory(targetDir);
            _cachedDbPath = Path.Combine(targetDir, "CalendarOfEvent.db");
            return _cachedDbPath;
        }

        public static SqliteConnection CreateConnection()
        {
            return new SqliteConnection($"Data Source={GetDatabasePath()}");
        }

        public static void InitializeDatabase()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            DbSeeder.Seed(db);
        }
    }
}
