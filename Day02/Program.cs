using System.Text;

var waypoints = "roygbv";

var program1 = File.ReadAllText("input.txt");
var answer1 = GetDistance(program1);
Console.WriteLine($"Answer 1: {answer1}");

var program2 = FindBestProgram(program1);
var answer2 = GetDistance(program2);
Console.WriteLine($"Answer 2: {answer2}");

int GetDistance(string program)
{
    var position = 0;
    var distance = 0;

    foreach (var next in program)
    {
        var nextPosition = waypoints.IndexOf(next);

        var delta = nextPosition - position;

        if (delta <= 0)
        {
            delta += waypoints.Length;
        }

        distance += delta;
        position = nextPosition;
    }

    return distance;
}

string FindBestProgram(string program)
{
    var result = new StringBuilder();
    var position = 0;

    var counts = program
        .GroupBy(x => x)
        .ToDictionary(g => g.Key, g => g.Count());

    foreach (var _ in program)
    {
        var next = FindFurthest(counts, position);
        counts[next]--;

        result.Append(next);
        position = waypoints.IndexOf(next);
    }

    return result.ToString();
}

char FindFurthest(Dictionary<char, int> counts, int position)
{
    while (true)
    {
        var next = waypoints[position];

        if (counts.TryGetValue(next, out int count) && count > 0)
        {
            return next;
        }

        position--;

        if (position < 0)
        {
            position += waypoints.Length;
        }
    }
}
