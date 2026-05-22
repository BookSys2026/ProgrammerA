using Microsoft.Data.SqlClient;
using System.Data;

namespace LibraryManagement;

public static class SqlHelper
{
    private static readonly string ConnStr = "Server=localhost;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null) cmd.Parameters.AddRange(parameters);
        var dt = new DataTable();
        conn.Open();
        using var reader = cmd.ExecuteReader();
        dt.Load(reader);
        return dt;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null) cmd.Parameters.AddRange(parameters);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, conn);
        if (parameters != null) cmd.Parameters.AddRange(parameters);
        conn.Open();
        return cmd.ExecuteScalar();
    }
}
