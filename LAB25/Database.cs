using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Data;
using System.IO;

namespace LAB25
{
    public class Database
    {
        private readonly string dbFile;
        private readonly string connectionString;

        public Database()
        {
            Batteries_V2.Init();

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            dbFile = Path.Combine(folder, "geography.db");
            connectionString = "Data Source=" + dbFile;

            CreateDatabase();
        }

        private SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        private void CreateDatabase()
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS Countries (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS ObjectTypes (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS GeoObjects (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT NOT NULL,
                    country_id INTEGER NOT NULL,
                    type_id INTEGER NOT NULL,
                    area REAL NOT NULL,
                    height REAL NOT NULL,
                    description TEXT,
                    FOREIGN KEY(country_id) REFERENCES Countries(id),
                    FOREIGN KEY(type_id) REFERENCES ObjectTypes(id)
                );

                INSERT OR IGNORE INTO Countries(name) VALUES
                ('Україна'),
                ('Польща'),
                ('Франція'),
                ('Італія'),
                ('Єгипет');

                INSERT OR IGNORE INTO ObjectTypes(name) VALUES
                ('Гора'),
                ('Річка'),
                ('Озеро'),
                ('Море'),
                ('Острів');
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetObjects(string searchText = "")
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT 
                    GeoObjects.id AS Id,
                    GeoObjects.name AS Назва,
                    Countries.name AS Країна,
                    ObjectTypes.name AS Тип,
                    GeoObjects.area AS Площа_або_довжина,
                    GeoObjects.height AS Висота_або_глибина,
                    GeoObjects.description AS Опис
                FROM GeoObjects
                JOIN Countries ON GeoObjects.country_id = Countries.id
                JOIN ObjectTypes ON GeoObjects.type_id = ObjectTypes.id
                WHERE GeoObjects.name LIKE @search
                ORDER BY GeoObjects.id DESC;
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        DataTable table = new DataTable();
                        table.Load(reader);
                        return table;
                    }
                }
            }
        }

        public DataTable GetCountries()
        {
            return GetSimpleTable("SELECT id, name FROM Countries ORDER BY name;");
        }

        public DataTable GetTypes()
        {
            return GetSimpleTable("SELECT id, name FROM ObjectTypes ORDER BY name;");
        }

        private DataTable GetSimpleTable(string sql)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }

        public void AddObject(string name, int countryId, int typeId, double area, double height, string description)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                INSERT INTO GeoObjects(name, country_id, type_id, area, height, description)
                VALUES(@name, @country, @type, @area, @height, @description);
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@country", countryId);
                    command.Parameters.AddWithValue("@type", typeId);
                    command.Parameters.AddWithValue("@area", area);
                    command.Parameters.AddWithValue("@height", height);
                    command.Parameters.AddWithValue("@description", description);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateObject(int id, string name, int countryId, int typeId, double area, double height, string description)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                UPDATE GeoObjects
                SET name = @name,
                    country_id = @country,
                    type_id = @type,
                    area = @area,
                    height = @height,
                    description = @description
                WHERE id = @id;
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@country", countryId);
                    command.Parameters.AddWithValue("@type", typeId);
                    command.Parameters.AddWithValue("@area", area);
                    command.Parameters.AddWithValue("@height", height);
                    command.Parameters.AddWithValue("@description", description);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteObject(int id)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = "DELETE FROM GeoObjects WHERE id = @id;";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public DataTable ReportByCountries()
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT 
                    Countries.name AS Країна,
                    COUNT(GeoObjects.id) AS Кількість_обєктів
                FROM Countries
                LEFT JOIN GeoObjects ON GeoObjects.country_id = Countries.id
                GROUP BY Countries.id, Countries.name
                ORDER BY Кількість_обєктів DESC;
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }

        public DataTable ReportByTypes()
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                SELECT 
                    ObjectTypes.name AS Тип,
                    COUNT(GeoObjects.id) AS Кількість_обєктів,
                    IFNULL(ROUND(AVG(GeoObjects.area), 2), 0) AS Середня_площа_або_довжина
                FROM ObjectTypes
                LEFT JOIN GeoObjects ON GeoObjects.type_id = ObjectTypes.id
                GROUP BY ObjectTypes.id, ObjectTypes.name
                ORDER BY Кількість_обєктів DESC;
                ";

                using (SqliteCommand command = new SqliteCommand(sql, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    return table;
                }
            }
        }
    }
}