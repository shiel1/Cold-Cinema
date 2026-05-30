using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Web;

namespace ColdCinema.DAL
{
    public static class SqlitePragma
    {
        public static void InitializeDatabase(SQLiteConnection connection)
        {
            bool isInit = true;

            string _pragmaKeysOn = "PRAGMA foreign_keys = ON",
                _pragmaKeysMode = "PRAGMA foreign_keys",
                _pragmaIntegrity = "PRAGMA integrity_check";

            // Enable foreign key support
            using (var enableForeignKeysCommand = new SQLiteCommand(_pragmaKeysOn, connection))
                enableForeignKeysCommand.ExecuteNonQuery();


            // Check foreign key mode
            using (var checkForeignKeysCommand = new SQLiteCommand(_pragmaKeysMode, connection))
                if (checkForeignKeysCommand.ExecuteScalar()?.ToString() != "1") isInit = false;

            // Check foreign key mode
            using (var checkIntegrityCommand = new SQLiteCommand(_pragmaIntegrity, connection))
                if (checkIntegrityCommand.ExecuteScalar()?.ToString() != "ok") isInit = false;


            if (!isInit)
            {
                throw new Exception("Failed to initialize database!");
            }
        }

        public static void InitTesterFunc()
        {

        }
    }
}