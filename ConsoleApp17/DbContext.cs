using Azure;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Text;

namespace ConsoleApp17;

internal class DbContext
{
    string connectionString = @"
    Data Source=DESKTOP-V6LBTLL\SQLEXPRESS02;
    Initial Catalog=AdoNetDb;
    Integrated Security=True;
    Pooling=False;
    MultipleActiveResultSets=False;
    Encrypt=False;
    TrustServerCertificate=True;
    Application Name=MyApp;
    Connect Timeout=30;";

    public DataTable GetAll(string tablename)
    {   
        using SqlConnection conn = new (connectionString);
        conn.Open();
        DataTable dt = new DataTable();
        string query = $"SELECT * FROM {tablename} ";
        using SqlCommand cmd = new(query, conn);
        using SqlDataReader reader = cmd.ExecuteReader();
        dt.Load(reader); 
        return dt;
    }

    public int Insert(string tableName,Dictionary<string,object>values)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        string columns= string.Join(",", values.Keys);
        string parameters = string.Join(",", values.Keys.Select(k => "@" + k));
        string query = $"INSERT INTO {tableName} ({columns}) VALUES ({parameters})";
        using SqlCommand cmd = new(query, conn);
        foreach (var item in values)
        {
            cmd.Parameters.AddWithValue("@" + item.Key, item.Value ?? DBNull.Value);
        }

        return cmd.ExecuteNonQuery();

    }

    public int Delete(string tableName,Dictionary<string, string> columns)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        string conditions = string.Join(" AND ", columns.Keys.Select(k => k + "=@" + k));
        string query = $"DELETE FROM {tableName} WHERE {conditions}";
        using SqlCommand cmd = new(query, conn);
        foreach (var item in columns)
        {
            cmd.Parameters.AddWithValue("@" + item.Key, item.Value);
        }
        return cmd.ExecuteNonQuery();

    }

    public int Update(string tableName, int id, Dictionary<string, object> values)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        string columns = string.Join(",", values.Keys.Select(k => k + "=@" + k));
        string query=$"UPDATE {tableName} SET {columns} WHERE id=@Id";
        using SqlCommand cmd = new(query, conn);
        foreach (var item in values)
        {
            cmd.Parameters.AddWithValue("@" + item.Key, item.Value ?? DBNull.Value);
        }
        cmd.Parameters.AddWithValue("@Id", id);
        return cmd.ExecuteNonQuery();
    }

    public int Create(string tableName,Dictionary<string, string> columns)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        StringBuilder sb = new StringBuilder();
        if (string.IsNullOrWhiteSpace(tableName))
        {
            throw new Exception("Invalid table name");
        }
        foreach (var column in columns)
        {
            sb.Append($"{column.Key} {column.Value},");
        }
        string columnsDefinition = sb.ToString().TrimEnd(',');
        string query = $"CREATE TABLE {tableName} ({columnsDefinition})";
        using SqlCommand cmd = new(query, conn);
        return cmd.ExecuteNonQuery();

    }

    public DataTable GetById(string tableName,int Id)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        DataTable dt = new DataTable();
        string query=$"SELECT * FROM {tableName} WHERE Id=@Id";
        using SqlCommand cmd = new(query, conn);
        cmd.Parameters.AddWithValue("@Id", Id);
        using SqlDataReader reader = cmd.ExecuteReader();
         dt.Load(reader);
        return dt;
    }
    public DataTable Search(string tableName,Dictionary <string,object> values)
    {
        using SqlConnection conn = new(connectionString);
        conn.Open();
        DataTable dt = new DataTable();
        string conditions = string.Join("AND", values.Keys.Select(k => k + "=@" + k));
        string query = $"SELECT * FROM {tableName} WHERE {conditions}";
        using SqlCommand cmd = new(query, conn);
        if (values != null)
        {
            foreach (var item in values)
            {
                cmd.Parameters.AddWithValue("@" + item.Key, item.Value ?? DBNull.Value);
            }
        }
        if (values == null || values.Count == 0)

        {
            throw new ArgumentException("Search values cannot be null or empty");
        }
        using SqlDataReader reader = cmd.ExecuteReader();
        dt.Load(reader);
        return dt;

    }
}
