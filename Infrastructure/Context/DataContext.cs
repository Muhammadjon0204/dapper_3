using System;
using System.Data;
using Npgsql;

namespace Infrastructure.Context;

public class DataContext
{

    private readonly string _connectionString = "Host = localhost ; Database = Instagramm ; Port = 5432 ; Username = postgres ; Password = mai2026";

    public IDbConnection CreateConnection()
    {
        var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
    

}
