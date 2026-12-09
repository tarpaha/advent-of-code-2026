using utils;

namespace solutions.tests;

public class Tests
{
    private static IEnumerable<TestCaseData> SolutionsTestCases
    {
        get
        {
            yield return new TestCaseData(new day_2026_12_01.app.Solution(), 558775350, 85599756);
            yield return new TestCaseData(new day_2026_12_02.app.Solution(), 3544, 5683);
            yield return new TestCaseData(new day_2026_12_03.app.Solution(), 292, 1021);
            yield return new TestCaseData(new day_2026_12_04.app.Solution(), 8052, 1984);
            yield return new TestCaseData(new day_2026_12_05.app.Solution(), 26346, 39894698);
        }
    }

    [TestCaseSource(nameof(SolutionsTestCases))]
    public void Test(ISolution solution, object? result1, object? result2)
    {
        if(result1 != null)
            Assert.That(solution.SolvePart1(), Is.EqualTo(result1));
        if(result2 != null)
            Assert.That(solution.SolvePart2(), Is.EqualTo(result2));
    }
}