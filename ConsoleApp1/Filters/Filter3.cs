//– Filter3 – filter out words that contains the letter ‘t’
public class Filter3:IFilter

{
    const string simbol = "t";
    public bool RemoveWord(string word)
    {
        if(word.Contains(simbol))
        {
        	return true;
        }
        else
        {
        	return false;
        }
    }
}
