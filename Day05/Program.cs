using System.Text.RegularExpressions;

var input = File.ReadAllText("input.txt");
var buttons = input.Trim().Split(" ").Select(Button.Parse).ToList();

HashSet<int> values = [0];
var presses = 3;

for (int press = 0; press < presses; press++)
{
    var newValues = new HashSet<int>();

    foreach (var button in buttons)
    {
        foreach (var value in values)
        {
            newValues.Add(button.Apply(value));
        }
    }

    values.UnionWith(newValues);
}

var answer1 = values.Sum();
Console.WriteLine($"Answer 1: {answer1}");

values = [0];
var previousCount = -1;

while (values.Count != previousCount)
{
    var newValues = new HashSet<int>();

    foreach (var button in buttons)
    {
        foreach (var value in values)
        {
            newValues.Add(button.ApplyConstraint(value));
        }
    }

    previousCount = values.Count;
    values.UnionWith(newValues);
}

var answer2 = values.Sum();
Console.WriteLine($"Answer 2: {answer2}");

abstract class Button
{
    public abstract int Apply(int input);

    public int ApplyConstraint(int input)
    {
        var output = Apply(input);

        if (output.ToString().Length > 4)
        {
            return input;
        }

        return output;
    }

    public static Button Parse(string input)
    {
        var valueRegex = new Regex(@"^\[(?<value>\d+)\]$");
        var multiplyRegex = new Regex(@"^\[\*(?<value>\d+)\]$");
        var divideRegex = new Regex(@"^\[/(?<value>\d+)\]$");
        var replaceRegex = new Regex(@"^\[(?<from>\d+)->(?<to>\d+)\]$");
        var octalRegex = new Regex(@"^\[oct]$");
        var backSpaceRegex = new Regex(@"^\[bksp\]$");

        var valueMatch = valueRegex.Match(input);
        var multiplyMatch = multiplyRegex.Match(input);
        var divideMatch = divideRegex.Match(input);
        var replaceMatch = replaceRegex.Match(input);
        var octalMatch = octalRegex.Match(input);
        var backSpaceMatch = backSpaceRegex.Match(input);

        if (valueMatch.Success)
        {
            return new ValueButton
            {
                Value = int.Parse(valueMatch.Groups["value"].Value)
            };
        }

        if (multiplyMatch.Success)
        {
            return new MultiplyButton
            {
                Value = int.Parse(multiplyMatch.Groups["value"].Value)
            };
        }

        if (divideMatch.Success)
        {
            return new DivideButton
            {
                Value = int.Parse(divideMatch.Groups["value"].Value)
            };
        }

        if (replaceMatch.Success)
        {
            return new ReplaceButton
            {
                From = replaceMatch.Groups["from"].Value,
                To = replaceMatch.Groups["to"].Value
            };
        }

        if (octalMatch.Success)
        {
            return new OctalButton();
        }

        if (backSpaceMatch.Success)
        {
            return new BackSpaceButton();
        }

        throw new Exception("Could not parse button");
    }
}

class ValueButton : Button
{
    public required int Value { get; init; }

    public override int Apply(int input)
    {
        return input * 10 + Value;
    }
}

class MultiplyButton : Button
{
    public required int Value { get; init; }

    public override int Apply(int input)
    {
        return input * Value;
    }
}

class DivideButton : Button
{
    public required int Value { get; init; }

    public override int Apply(int input)
    {
        return input / Value;
    }
}

class ReplaceButton : Button
{
    public required string From { get; init; }
    public required string To { get; init; }

    public override int Apply(int input)
    {
        return int.Parse(input.ToString().Replace(From, To));
    }
}

class OctalButton : Button
{
    public override int Apply(int input)
    {
        return int.Parse(Convert.ToString(input, 8));
    }
}

class BackSpaceButton : Button
{
    public override int Apply(int input)
    {
        return input / 10;
    }
}
