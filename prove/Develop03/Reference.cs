using System;

public class Reference
{
    private string _scripture;
    private List<Word> _words = new List<Word>();

    public Reference(string reference)
    {
        _scripture = reference;
    }
    public string GetScripture()
    {
        return _scripture;
    }
    public void AddWords(List<Word> words)
    {
        foreach(Word word in words)
        {
            _words.Add(word);
        }
    }

    public List<Word> GetWords()
    {
        return _words;
    }

    public string GetAllWords()
    {
        string output = "";
        foreach(Word w in _words)
        {
            output += w.GetWord() + " ";
        }
        return output;
    }

    public void HideSomeWords(int times)
    {
        for (int i = times; i >= 0; i--)//everything is checked each loop to make sure we dont get any unecessary loops.
        {
            List<Word> shownWords = new List<Word>();
            foreach(Word w in _words)
            {
                if (!w.GetHidden())
                {
                    shownWords.Add(w);
                }
            }
            if (shownWords.Count > 0)
            {
                Random r = new Random();
                Word randomWord = shownWords[r.Next(0,shownWords.Count)];
                Word selectedWord = _words.Find(word => word == randomWord);
                selectedWord.Hide();
            }
        }
    }
}