using Point = (int X, int Y);

var input = File.ReadAllLines("input.txt");
var instructions = input.Select(Parse).ToList();

var lights = instructions
    .SelectMany(i => i.To.Append(i.From))
    .Distinct()
    .ToDictionary(id => id, id => new Light { Id = id });

foreach (var instruction in instructions)
{
    var from = lights[instruction.From];

    foreach (var id in instruction.To)
    {
        var to = lights[id];

        from.Connections.Add(to);
        to.Connections.Add(from);
    }
}

var size = (int)Math.Sqrt(lights.Count);
var grid = new Light[size, size];

for (int y = 0; y < size; y++)
{
    for (int x = 0; x < size; x++)
    {
        var connections = CountConnections(size, x, y);
        var neighbours = new List<Light>();

        if (x > 0)
        {
            neighbours.Add(grid[x - 1, y]);
        }

        if (y > 0)
        {
            neighbours.Add(grid[x, y - 1]);
        }

        grid[x, y] = lights.Values.First(l => !l.Placed && l.Connections.Count == connections && neighbours.All(l.Connections.Contains));
        grid[x, y].Placed = true;
        grid[x, y].Location = (x, y);
    }
}

var center = size / 2;
var answer1 = grid[center, center].Id;
Console.WriteLine($"Answer 1: {answer1}");

var orientations = new List<Orientation>
{
    new Orientation { Size = size, Rotations = 0, Flipped = false },
    new Orientation { Size = size, Rotations = 0, Flipped = true },
    new Orientation { Size = size, Rotations = 1, Flipped = false },
    new Orientation { Size = size, Rotations = 1, Flipped = true },
    new Orientation { Size = size, Rotations = 2, Flipped = false },
    new Orientation { Size = size, Rotations = 2, Flipped = true },
    new Orientation { Size = size, Rotations = 3, Flipped = false },
    new Orientation { Size = size, Rotations = 3, Flipped = true },
};

var locations = new List<Point> { lights[1].Location, lights[2].Location, lights[3].Location };

// example
//var required = new List<Point> { (11, 20), (10, 22), (12, 20) };
//var targetId = 7;

// assignment
var required = new List<Point> { (47, 30), (29, 59), (56, 35) };
var targetId = 2026;

var match = orientations
    .Select(o => TryMatchingOrientation(o, locations, required))
    .OfType<(Orientation Orientation, Point Delta)>()
    .Single();

var targetOriented = match.Orientation.Apply(lights[targetId].Location);
var targetLocation = Add(targetOriented, match.Delta);

Console.WriteLine($"Answer 2: {targetLocation.X},{targetLocation.Y}");

(int From, List<int> To) Parse(string raw)
{
    var parts = raw.Split(['-', ','], StringSplitOptions.RemoveEmptyEntries);
    var ids = parts.Select(int.Parse).ToList();

    return (ids[0], ids[1..]);
}

int CountConnections(int size, int x, int y)
{
    var connections = 0;

    if (x > 0)
    {
        connections++;
    }

    if (x < size - 1)
    {
        connections++;
    }

    if (y > 0)
    {
        connections++;
    }

    if (y < size - 1)
    {
        connections++;
    }

    return connections;
}

(Orientation Orientation, Point Delta)? TryMatchingOrientation(Orientation orientation, List<Point> locations, List<Point> required)
{
    locations = locations.Select(orientation.Apply).ToList();

    var delta = Subtract(required[0], locations[0]);

    for (int i = 0; i < locations.Count; i++)
    {
        if (!Equals(Add(locations[i], delta), required[i]))
        {
            return null;
        }
    }

    return (orientation, delta);
}

Point Add(Point a, Point b)
{
    return (a.X + b.X, a.Y + b.Y);
}

Point Subtract(Point a, Point b)
{
    return (a.X - b.X, a.Y - b.Y);
}

bool Equals(Point a, Point b)
{
    return a.X == b.X && a.Y == b.Y;
}

class Light
{
    public int Id { get; set; }
    public List<Light> Connections { get; } = [];

    public bool Placed { get; set; }
    public Point Location { get; set; }
}

class Orientation
{
    public int Size { get; set; }
    public int Rotations { get; set; }
    public bool Flipped { get; set; }

    public Point Apply(Point location)
    {
        for (int i = 0; i < Rotations; i++)
        {
            location = Rotate(location);
        }

        if (Flipped)
        {
            location = Flip(location);
        }

        return location;
    }

    public Point Rotate(Point location)
    {
        return (Size - location.Y - 1, location.X);
    }

    public Point Flip(Point location)
    {
        return (location.Y, location.X);
    }
}
