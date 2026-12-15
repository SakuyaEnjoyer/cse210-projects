using System;
using System.Threading.Channels;

public class Scriptures
{
    private List<Reference> _scriptureList = new List<Reference>();
    public void GetRandomScriptures()
    {
        var lines = File.ReadAllLines("scriptures.txt");
        foreach (var line in lines)
        {
            var parts = line.Split("|");
            if (parts.Length >= 2)
            {
                try
                {
                    Reference reference = new Reference(parts[0]);//base reference made
                    Console.WriteLine("Initial reference made");
                    string[] scriptureWords = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);//get individual words
                    List<Word> sWords = new List<Word>();
                    foreach(string s in scriptureWords)
                    {
                        sWords.Add(new Word(s));
                        Console.WriteLine("Word added");
                    }
                    reference.AddWords(sWords);
                    Console.WriteLine("All words added");
                    _scriptureList.Add(reference);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Failed to read scripture: {e.Message}");
                }
            }            
        }
    }

    public List<Reference> GetReferences()
    {
        return _scriptureList;
    }
}