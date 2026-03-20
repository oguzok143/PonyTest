using System.Collections.Generic;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace PonyTest.Models;

public class QuestionRepository : BaseRepository<Question>
{
    public QuestionRepository(IOptions<DBSettings> dbSettings) : base(dbSettings)
    {
    }

    public override List<Question> GetAll()
    {
        OpenConnection();
        List<Question> questions = new();
        string sql = "select * from pony_test_db.Questions q ";
        using (var mc = new MySqlCommand(sql,  connection))
        using (var reader = mc.ExecuteReader())
        {
            while (reader.Read())
            {
                var row = new Question
                {
                    Id = reader.GetInt32("id"),
                    TestId = reader.GetInt32("test_id"),
                    QuestionText = reader.GetString("question_text"),
                    OptionA = reader.GetString("option_a"),
                    OptionB = reader.GetString("option_b"),
                    OptionC = reader.GetString("option_c"),
                    CorrectOption = reader.GetString("correct_option"),
                };
                questions.Add(row);
            }
        }
        CloseConnection();
        return questions;
    }

    public override void Insert(Question entity)
    {
        throw new System.NotImplementedException();
    }

    public override bool Update(Question entity)
    {
        throw new System.NotImplementedException();
    }

    public override bool Delete(Question entity)
    {
        throw new System.NotImplementedException();
    }
}