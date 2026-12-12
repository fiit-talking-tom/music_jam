namespace MusicJam.Runtime.Models;

public class Log
{
    public List<string> Logs { get; set; } = new();

    public void AddLog(string log)
    {
        Logs.Add(log);
    }
}