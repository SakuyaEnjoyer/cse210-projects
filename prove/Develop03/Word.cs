using System;

public class Word
{
    private string _word;
    private bool _isHidden;

    public Word(string word)
    {
        _word = word;
    }

    public string GetWord()
    {
        return _word;
    }
    public bool GetHidden()
    {
        return _isHidden;
    }

    public void Hide()
    {
        int wordLength = _word.Length;
        string censor = "";
        for (int i = wordLength; i > 0; i--)
        {
            censor += "_";
        }
        _word = censor;
        _isHidden = true;
    }
}