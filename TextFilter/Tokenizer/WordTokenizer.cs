using System.Text.RegularExpressions;

public class WordTokenizer
{
    string[] wordsPerLine;
    int wordInLine = 0;
    public WordTokenizer(string line)
    {
        wordsPerLine = Regex.Split(line, @"\W+|.,");
        wordInLine = 0;
    }

    public string? GetNextWord()
    {
        if(wordInLine<wordsPerLine.Count())
        {
          return wordsPerLine[wordInLine++];
        }
        else
        {
            return null;
        }
    }
    public bool IsPunctuation()
    {
        return false;
        //throw new NotImplementedException();
    }
}