namespace day_2026_12_03.tests;

public class SolverTests
{
    [TestCase("""
              #...#
              .....
              .....
              .....
              #...#
              """, 1),
     TestCase("""
              .#..#
              .....
              .....
              .#..#
              .....
              """, 1),
     TestCase("""
              .....
              .....
              .##..
              .##..
              .....
              """, 1),
     TestCase("""
              #.###
              .##.#
              ##.##
              .#.#.
              .##.#
              """, 1),

     TestCase("""
              #..#
              .##.
              .##.
              #..#
              """, 2),
     TestCase("""
              #...#
              .....
              ..#.#
              .....
              #.#.#
              """, 2),
     TestCase("""
              #...#..
              .......
              ..#...#
              .......
              #...#..
              .......
              ..#...#
              """, 2),
     TestCase("""
              .##..
              .##.#
              .....
              #.##.
              ..##.
              """, 2),
        
     TestCase("""
              #.#.#
              .....
              #.#.#
              .....
              #.#.#
              """, 5),

     TestCase("""
              #####
              #####
              #####
              #####
              #####
              """, 30)
    ]
    public void Part1(string input, int count)
    {
        Assert.That(Solver.Part1(Parser.Parse(input)), Is.EqualTo(count));
    }
    
    [Test]
    public void Part2()
    {
        Assert.Pass();//Assert.That(Solver.Part2(Parser.Parse(Input)), Is.Null);
    }
}