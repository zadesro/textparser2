public class Reader : IDisposable
{
    StreamReader sr;
    public Reader(string filePath)
    {
        sr = new StreamReader(filePath);
    }

    public string ReadLine()
    {
        var line = sr.ReadLine();
        return line;
    }

    public bool IsEof()
    {
        return sr.Peek() >= 0;
    }

    public void Dispose()
    {
        sr.Dispose();
    }
}
