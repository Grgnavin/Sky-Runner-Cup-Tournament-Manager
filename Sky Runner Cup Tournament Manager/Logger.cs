using System;
using System.IO;

/// <summary>
/// Singleton logger. In this lab it writes to log.txt only,
/// so log lines do not clutter the screen.
/// </summary>
public class Logger
{
    private static Logger instance;
    private static string logFile = "log.txt";

    private Logger() { }

    public static Logger GetInstance()
    {
        if (instance == null)
            instance = new Logger();
        return instance;
    }

    public void Log(string message)
    {
        string entry = "[LOG - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message;
        File.AppendAllText(logFile, entry + Environment.NewLine);
    }
}
