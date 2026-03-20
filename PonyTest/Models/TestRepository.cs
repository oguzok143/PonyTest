using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace PonyTest.Models;

public class TestRepository : BaseRepository<Test>
{
    public TestRepository(IOptions<DBSettings> dbSettings) : base(dbSettings)
    {
    }

    public override List<Test> GetAll()
    {
        OpenConnection();
        List<Test> tests = new();
        string sql = "select * from pony_test_db.Tests t ";
        using (var mc = new MySqlCommand(sql,  connection))
        using (var reader = mc.ExecuteReader())
        {
            while (reader.Read())
            {
                var row = new Test
                {
                    Id = reader.GetInt32("Id"),
                    Title = reader.GetString("Title")
                };
                tests.Add(row);
            }
        }
        CloseConnection();
        return tests;
    }

    public override void Insert(Test entity)
    {
        throw new System.NotImplementedException();
    }

    public override bool Update(Test entity)
    {
        throw new System.NotImplementedException();
    }

    public override bool Delete(Test entity)
    {
        throw new System.NotImplementedException();
    }
    
}