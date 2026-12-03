// Filter1 – filter out all the words that contains a vowel in the middle of the word – the centre 1 or 2 letters
//("clean" middle is ‘e’, "what" middle is ‘ha’, "currently" middle is ‘e’ and should be filtered, "the", "rather" 
public class Filter1:IFilter
{
    string[] vowels = new string[] {'a','e','i','o','u' };
    public bool ApplyFilter(string word)
    {
        string middle = string.Empty;
        if(word.Length%2 == 0)
        {
            middle = word.Substring(word.Length/2 - 1, 1);
        }
        else
        {
            middle = word.Substring(word.Length/2, 2);
        }

        if(vowels.Contains(middle.ToArray()))
        {
            return true;
        }

        return false;
    }
}
