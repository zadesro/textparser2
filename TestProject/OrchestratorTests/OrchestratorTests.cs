using TextFilter.Filters;
using NSubstitute;

namespace TestProject.FilterTests
{
    public class OrchestratorTests
    {
        [Fact]  
        public void OrchestratorTests_WhenCalled_TheFilterAreExecuted()
        {
            var filterComposition = Substitute.For<FilterComposition>();
            filterComposition.AddFilter(new Filter1());
            var orchestrator = new Orchestrator(@"dummy.txt", filterComposition);

            filterComposition.Received(1).Execute(" ");
        }
    }
}