using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace PonyTest.Models;

public abstract class BaseRepository<T> : IDisposable, IRepository<T> where T : class
{
    protected MySqlConnection connection;

    public BaseRepository(IOptions<DBSettings> dbSettings)
    {
        connection = new MySqlConnection(dbSettings.Value.ConnectionString);
    }
    
    public abstract List<T> GetAll();
    public abstract void Insert(T entity);
    public abstract bool Update(T entity);
    public abstract bool Delete(T entity);
    
    public bool OpenConnection()
    {
        try
        {
            connection.Open();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public bool CloseConnection()
    {
        try
        {
            connection.Close();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public bool ExecuteNonQuery(string query)
    {
        using var cmd = new MySqlCommand(query, connection);
        return cmd.ExecuteNonQuery() > 0;
    }
    
    public void Dispose()
    {
        connection.Dispose();
    }
}