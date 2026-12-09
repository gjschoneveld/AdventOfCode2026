var input = File.ReadAllLines("input.txt");
var values = input.Select(x => x.Split(' ')[^1]).ToList();

var seed = values[0];
var start = int.Parse(values[1]) - 1; // - 1 because our indices are zero based
var length = int.Parse(values[2]);

var sequence = new Sequence(seed);

while (sequence.Data.Count < start + length)
{
    sequence.Expand();
}

var answer1 = new string(sequence.Data.GetRange(start, length).ToArray());
Console.WriteLine($"Answer 1: {answer1}");

var answer2 = GetPassword(seed, start + 100000000000000, length);
Console.WriteLine($"Answer 2: {answer2}");

string GetPassword(string seed, long start, int length)
{
    var sequence = new Sequence(seed);

    int sourceIndex = 0;
    long targetIndex = seed.Length;
    int count = 1;

    var letterIndices = Enumerable.Range(0, length).Select(i => start + i).ToList();
    var letters = new Dictionary<long, char>();

    while (letters.Count < letterIndices.Count)
    {
        if (sequence.Data.Count < sourceIndex + count)
        {
            sequence.Expand();
        }

        foreach (var index in letterIndices)
        {
            if (targetIndex <= index && index < targetIndex + count)
            {
                letters[index] = sequence.Data[(int)(sourceIndex + count - (index - targetIndex) - 1)];
            }
        }

        targetIndex += count;
        sourceIndex++;
        count++;
    }

    return new string(letters.OrderBy(kv => kv.Key).Select(kv => kv.Value).ToArray());
}

class Sequence
{
    public List<char> Data { get; set; } = [];

    public int Index { get; set; } = 0;
    public int Count { get; set; } = 1;

    public Sequence(string seed)
    {
        Data.AddRange(seed);
    }

    public void Expand()
    {
        var section = Data.GetRange(Index, Count);
        section.Reverse();
        Data.AddRange(section);

        Index++;
        Count++;
    }
}
