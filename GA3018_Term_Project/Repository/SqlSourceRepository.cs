using GA3018_Term_Project.Model;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GA3018_Term_Project.Repository
{
    public sealed class SqlSourceRepository : RepositoryInterface
    {
        private const string CreateTable = """
        CREATE TABLE IF NOT EXISTS Sources (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Type TEXT NOT NULL,
            Description TEXT NOT NULL,
            ImageUrl TEXT
        );
        """;

        public SqlSourceRepository()
        {
            using SqliteConnection conn = Open();
            using SqliteCommand create = new(CreateTable, conn);
            create.ExecuteNonQuery();

            using SqliteCommand count = new("SELECT COUNT(*) FROM Sources;", conn);
            if (Convert.ToInt64(count.ExecuteScalar()) > 0) return;
        }

        private static SqliteConnection Open()
        {
            SqliteConnection conn = new("Data Source=sources.db");
            conn.Open();
            return conn;
        }

        public List<Source> GetAllSource()
        {
            using SqliteConnection conn = Open();
            using SqliteCommand cmd = new(
                "SELECT Id, Name, Type, Description, ImageUrl FROM Sources ORDER BY Id;", conn);
            using SqliteDataReader reader = cmd.ExecuteReader();

            List<Source> result = [];
            while (reader.Read())
            {
                result.Add(new Source(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? SourceType.None : (SourceType)reader.GetInt32(2),
                    reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)));
            }
            return result;
        }

        public List<Source> GetSource(string text)
        {
            using SqliteConnection conn = Open();
            using SqliteCommand cmd = new(
                "SELECT Id, Name, Type, Description, ImageUrl FROM Sources WHERE Name LIKE @text;", conn);
            cmd.Parameters.AddWithValue("@text", $"%{text.Trim()}%");
            using SqliteDataReader reader = cmd.ExecuteReader();

            List<Source> result = [];
            while (reader.Read())
            {
                result.Add(new(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? SourceType.None : (SourceType)reader.GetInt32(2),
                    reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)));
            }
            return result;
        }

        public void AddSource(Source s)
        {
            using SqliteConnection conn = Open();
            Insert(conn, s);
        }

        // SQL Injection 방지
        // 값을 SQL 안에 직접 넣지 않고 이름 붙인 매개변수로 넘김 
        private static void Insert(SqliteConnection conn, Source s)
        {
            using SqliteCommand cmd = new(
                "INSERT INTO Sources (Name, Type, Description, ImageUrl) VALUES (@name, @type, @description, @imageUrl);",
                conn);
            cmd.Parameters.AddWithValue("@name", s.Name);
            cmd.Parameters.AddWithValue("@type", (object?)s.Type ?? SourceType.None);
            cmd.Parameters.AddWithValue("@description", (object?)s.Description ?? "설명");
            cmd.Parameters.AddWithValue("@imageUrl", (object?)s.ImageUrl ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void RemoveSource(int id)
        {
            using SqliteConnection conn = Open();
            using SqliteCommand cmd = new("DELETE FROM Sources WHERE Id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
