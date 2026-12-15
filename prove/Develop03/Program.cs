using System;

class Program
{
    
    static void Main(string[] args)
    {
        string userIn = "";

        Scriptures scrip = new Scriptures();
        scrip.GetRandomScriptures();
        Random r = new Random();
        Reference reference = new Reference("test");
        if (scrip.GetReferences().Count > 0)
        {
            reference = scrip.GetReferences()[r.Next(0,scrip.GetReferences().Count)];
        }
        else
        {
            Console.WriteLine("No scriptures loaded.");
        }
        
        while (userIn != "quit")
        {
            Console.Clear();
            Console.WriteLine(reference.GetScripture()+"\n"+reference.GetAllWords());
            Console.WriteLine("Press enter to continue or type 'quit' to finish:");
            if (reference.GetWords().All(word => word.GetHidden() == true))//no more words
            {
                return;
            }
            userIn = Console.ReadLine();
            reference.HideSomeWords(3);
        }
    }
}