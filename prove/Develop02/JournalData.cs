using System;

public class JournalData
{
    public DateTime Date { get; set; }
    public string Title { get; set; }
    public string Contents { get; set; }

    public List<string> prompts = new List<string> {"What did you accomplish today?", "What could you be thankful for today?", "What did you eat today?", "What did you do to better yourself today?",
    "Who do you think might need help?", "What do you need help with today?", "What could you do better tomorrow?"};

    Random r = new Random();
    public void EntryInput()
    {
        Console.WriteLine("Take some time to consider the following prompt.");
        int rprompt = r.Next(0,prompts.Count);
        Console.WriteLine(prompts[rprompt-1]);//random prompt
        Thread.Sleep(5000);
        Console.WriteLine("Please enter the title for this entry.");
        string title = Console.ReadLine();
        Console.WriteLine("Now you may write out your entry.");
        string contents = Console.ReadLine();
        Date = DateTime.Now;
        Title = title;
        Contents = contents;
    }

    public JournalData(JournalData journalData)
    {
        Date = journalData.Date;
        Title = journalData.Title;
        Contents = journalData.Contents;
    }
    public JournalData(DateTime date, string title, string contents)
    {
        Date = date;
        Title = title;
        Contents = contents;
    }
    public JournalData()
    {
        
    }
}