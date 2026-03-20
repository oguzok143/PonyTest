using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace PonyTest.Models;

public class ResultRepository : BaseRepository<Result>
{
    public ResultRepository(IOptions<DBSettings> dbSettings) : base(dbSettings)
    {
    }

    public override List<Result> GetAll()
    {
        throw new System.NotImplementedException();
    }

    public override void Insert(Result entity)
    {
        OpenConnection();
        string sql = "INSERT INTO pony_test_db.Results (id, user_name, test_id, score_percent, grade, test_date) VALUES(0, @UserName, @TestId, @ScorePercent, @Grade, @TestDate);";
        var parameters = new MySqlParameter[]
        {
            new MySqlParameter("@UserName", entity.UserName),
            new MySqlParameter("@TestId", entity.TestId),
            new MySqlParameter("@ScorePercent", entity.ScorePercent),
            new MySqlParameter("@Grade", entity.Grade),
            new MySqlParameter("@TestDate", entity.TestDate)
        };
        CloseConnection();
    }

    public override bool Update(Result entity)
    {
        throw new System.NotImplementedException();
    }

    public override bool Delete(Result entity)
    {
        throw new System.NotImplementedException();
    }
}