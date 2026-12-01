var input = File.ReadAllLines("input.txt");
var ids = input.Select(int.Parse).ToList();

var counts = ids
    .GroupBy(id => id)
    .Select(g => (Id: g.Key, Count: g.Count()))
    .ToList();

var answer1 = counts
    .OrderByDescending(x => x.Count)
    .Take(3)
    .Select(x => x.Id)
    .Aggregate((a, b) => a * b);

Console.WriteLine($"Answer 1: {answer1}");

var answer2 = counts
    .OrderBy(x => x.Count)
    .Take(3)
    .Select(x => x.Id)
    .Aggregate((a, b) => a * b);

Console.WriteLine($"Answer 2: {answer2}");
