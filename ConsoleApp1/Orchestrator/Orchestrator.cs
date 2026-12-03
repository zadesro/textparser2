using ConsoleApp1.Filters;

public class Orchestrator
{
    public Orchestrator(string filePath)
    {
        Reader reader = new Reader(filePath);

        FilterComposition filterComposition = new FilterComposition();
        filterComposition.AddFilter(new Filter1());
        filterComposition.AddFilter(new Filter2());
        filterComposition.AddFilter(new Filter3());

        do
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                break;
            }

            WordTokenizer tokenizer = new WordTokenizer(line);
            var word = tokenizer.GetNextWord();

            while (word != null)
            {
                if (string.IsNullOrWhiteSpace(word))
                {
                    break;
                }

                if (tokenizer.IsPunctuation())
                {
                    Console.Write(word);
                    continue;
                }

                if (filterComposition.Execute(word))
                {
                    Console.Write(word);
                    //TODO : add the correct spacing
                    Console.Write(" ");
                }
                word = tokenizer.GetNextWord();
            }
        }
        while (!reader.IsEof());
    }
}