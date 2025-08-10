using System;
using System.IO;

public class Logger
{
    private string _logFilePath = "mindfulness_log.txt";

    public void LogActivity(string activityName, int duration)
    {
        string logEntry = $"{DateTime.Now}: Completed {activityName} for {duration} seconds.";
        File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
    }
}
