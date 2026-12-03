//Filter2 – filter out words that have length less than 3
public class Filter2:IFilter
{
    public bool ApplyFilter(string word)
    {
        if(word.Length<3)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}