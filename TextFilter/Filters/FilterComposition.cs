namespace ConsoleApp1.Filters
{
    internal class FilterComposition
    {
        List<IFilter> filters = new List<IFilter>();
        public void AddFilter(IFilter filter)
        {
            filters.Add(filter);
        }
        public bool Execute(string word)
        {
            bool result;
            foreach (IFilter f in filters)
            {
                if (f.RemoveWord(word))
                    return true;
            }

            return false;
        }
    }
}