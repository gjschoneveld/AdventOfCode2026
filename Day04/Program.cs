var barcodes = File.ReadAllLines("input.txt");

var answer1 = barcodes.Sum(GetInstructionSize);
Console.WriteLine($"Answer 1: {answer1}");

var barcode = string.Join("", barcodes);
var answer2 = GetInstructionSize(barcode);
Console.WriteLine($"Answer 2: {answer2}");

int GetInstructionSize(string barcode)
{
    int size = 1;

    while (!IsValidSize(barcode, size))
    {
        size++;
    }

    return size;
}

bool IsValidSize(string barcode, int size)
{
    var colors = new Dictionary<int, char>();

    foreach (var chunk in barcode.Chunk(size))
    {
        for (int i = 0; i < chunk.Length; i++)
        {
            if (chunk[i] == '?')
            {
                continue;
            }

            if (colors.TryGetValue(i, out char color) && color != chunk[i])
            {
                return false;
            }

            colors[i] = chunk[i];
        }
    }

    return true;
}
