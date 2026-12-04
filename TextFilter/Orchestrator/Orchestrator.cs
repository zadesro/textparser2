using TextFilter.Filters;

public class Orchestrator
{
    public Orchestrator(string filePath, FilterComposition filterComposition)
    {
        Reader reader = new Reader(filePath);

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
                    //TODO : add the correct punctuation instead of space
                    Console.Write(" ");
                }
                word = tokenizer.GetNextWord();
            }
        }
        while (!reader.IsEof());
    }
}