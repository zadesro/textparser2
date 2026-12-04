namespace TestProject.FilterTests
{
    public class Filter1Tests
    {
        [Fact]  
        public void Filter1_WhenOnlyVowels_TheFilterResult()
        {
            var filter1 = new Filter1();
            var result = filter1.RemoveWord("aaa");
            Assert.True(result);
        }

        [Fact]
        public void Filter1_WhenOnlyConsonant_TheFilterResult()
        {
            var filter1 = new Filter1();
            var result = filter1.RemoveWord("bbb");
            Assert.False(result);
        }

        [Fact]
        public void Filter1_WhenInnerVowel_TheFilterResult()
        {
            var filter1 = new Filter1();
            var result = filter1.RemoveWord("bab");
            Assert.True(result);
        }
    }
}
