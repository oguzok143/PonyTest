using System;

namespace PonyTest.Models;

public class Result
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public int TestId { get; set; }
    public decimal ScorePercent { get; set; }
    public string Grade { get; set; }
    public DateTime TestDate { get; set; }
}