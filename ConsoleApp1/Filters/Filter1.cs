// Filter1 – filter out all the words that contains a vowel in the middle of the word – the centre 1 or 2 letters
//("clean" middle is ‘e’, "what" middle is ‘ha’, "currently" middle is ‘e’ and should be filtered, "the", "rather" 
public class Filter1:IFilter
{
    char[] vowels = new char[] {'a','e','i','o','u' };
    public bool RemoveWord(string word)
    {

        string middle = string.Empty;
        if(word.Length%2 == 0)
        {
            middle = word.Substring(word.Length/2 - 1, 1);
            if (vowels.Contains(middle[0])){
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            if(word.Length==1)
            {
                if (vowels.Contains(word[0]))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            
            middle = word.Substring(word.Length/2, 2);

            if (vowels.Contains(middle[0]) || vowels.Contains(middle[1]))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
