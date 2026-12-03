using Point = (int X, int Y);

var input = File.ReadAllLines("input.txt");
var trees = FindTrees(input);

var squares = 0;

foreach (var upperLeft in trees)
{
    var upperRights = trees.Where(p => p.Y == upperLeft.Y && p.X > upperLeft.X).ToList();

    foreach (var upperRight in upperRights)
    {
        var delta = upperRight.X - upperLeft.X;
        var lowerLeft = (upperLeft.X, upperLeft.Y + delta);
        var lowerRight = (upperRight.X, upperRight.Y + delta);

        if (trees.Contains(lowerLeft) && trees.Contains(lowerRight))
        {
            squares++;
        }
    }
}

Console.WriteLine($"Answer 1: {squares}");

squares = 0;

foreach (var upperLeft in trees)
{
	var upperRights = trees.Where(p => p.Y >= upperLeft.Y && p.X > upperLeft.X).ToList();

	foreach (var upperRight in upperRights)
	{
        var deltaX = upperRight.X - upperLeft.X;
        var deltaY = upperRight.Y - upperLeft.Y;

        var lowerLeft = (upperLeft.X - deltaY, upperLeft.Y + deltaX);
        var lowerRight = (upperRight.X - deltaY, upperRight.Y + deltaX);

        if (trees.Contains(lowerLeft) && trees.Contains(lowerRight))
        {
            squares++;
        }
    }
}

Console.WriteLine($"Answer 2: {squares}");

HashSet<Point> FindTrees(string[] input)
{
	var result = new HashSet<Point>();

    for (int y = 0; y < input.Length; y++)
	{
		for (int x = 0; x < input[y].Length; x++)
		{
			if (input[y][x] == '#')
			{
				result.Add((x, y));
			}

		}
	}

	return result;
}
