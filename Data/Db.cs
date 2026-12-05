using System.IO;
using Microsoft.Data.Sqlite;

namespace Электронная_система_центра_ремонта_компьютерной_техники;

public static class Db
{
    
    public static string FilePath { get; } =
        Path.Combine(AppContext.BaseDirectory, "repair.db");

    
    public static string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = FilePath,
        ForeignKeys = true
    }.ToString();

    
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }


    public static int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);

        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;

        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);

        var result = command.ExecuteScalar();
        return result is DBNull ? null : result;
    }
}
