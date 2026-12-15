using System;

public class Logger
{
    public static void LogWrite(JournalData data)
    {
        File.AppendAllText("Journallog.txt", $"{data.Date},{data.Title},{data.Contents}" + Environment.NewLine);   
    }
    public static List<JournalData> LogRead()
    {
        var lines = File.ReadAllLines("Journallog.txt");
        List<JournalData> restoredEntries = new List<JournalData>();

        foreach (var line in lines)
        {
            var parts = line.Split(",");
            if (parts.Length >= 3)
            {
                try
                {
                    restoredEntries.Add(new JournalData(DateTime.Parse(parts[0]), parts[1], parts[2]));
                }
                catch
                {
                    Console.WriteLine("Failed to read journal entry");
                }
            }            
        }
        return restoredEntries;
    }
}