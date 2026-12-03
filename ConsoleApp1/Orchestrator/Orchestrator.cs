public class Orchestrator
{
    public Orchestrator(string filePath)
    {
        Reader reader = new Reader(filePath);
        Filter1 filter1 = new Filter1();
        Filter2 filter2 = new Filter2();
        Filter3 filter3 = new Filter3();
        do
        {
            string line = reader.ReadLine();
            WordTokenizer tokenizer = new WordTokenizer(line);
            var word = tokenizer.GetNextWord();

            while(word!=null)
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

                //implementare mai buna, dar hai sa incep asa.. . filtrele trebuie sa fie injectate
                if (!filter1.ApplyFilter(word) && !filter2.ApplyFilter(word) && !filter3.ApplyFilter(word))
                {
                    Console.Write(word);
                }

                word = tokenizer.GetNextWord();
            }
        }
        while (!reader.IsEof());
        }
}