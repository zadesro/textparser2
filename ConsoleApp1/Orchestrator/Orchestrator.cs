public class Orchestrator
{
    public Orchestrator(string filePath)
    {
        Reader reader = new Reader(filePath);
        Filter1 filter1 = new Filter1();
        Filter2 filter2 = new Filter2();
        Filter3 filter3 = new Filter3();
        int lineCounter = 0;
        do
        {
            string line = reader.ReadLine();
            lineCounter ++;
            if(line == null)
            {
                break;
            }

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
                if (!filter1.RemoveWord(word) && !filter2.RemoveWord(word) && !filter3.RemoveWord(word))
                {
                    Console.Write(word);
                }

                word = tokenizer.GetNextWord();
            }
        }
        while (!reader.IsEof());
        }
}