using System;
using TextFilter.Filters;
internal static class Program
{
    private static void Main(string[] args)
    {
        //TODO: a better approach here is to inject the filter with DI
        FilterComposition filterComposition = new FilterComposition();
        filterComposition.AddFilter(new Filter1());
        filterComposition.AddFilter(new Filter2());
        filterComposition.AddFilter(new Filter3());
        Orchestrator Orchestrator = new Orchestrator(@"InputData\Input.txt", filterComposition);

        Console.ReadLine();
    }
}
