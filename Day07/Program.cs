using LinearAlgebra;
using System.Numerics;
using Point = (int X, int Y);

var input = File.ReadAllLines("input.txt");
var instructions = input.Select(Instruction.Parse).ToList();
    
var lookup = instructions.DistinctBy(i => i.Id).ToDictionary(i => i.Id);

var answer1 = lookup["SHOVEL"].GetLocation(lookup);
Console.WriteLine($"Answer 1: {answer1.X},{answer1.Y}");

// Takes 3 minutes to calculate
var answer2 = GetLocation(instructions, "X");
Console.WriteLine($"Answer 2: {answer2.X},{answer2.Y}");

Point GetLocation(List<Instruction> instructions, string id)
{
    var ids = instructions
        .SelectMany(i => i.GetIds())
        .Distinct()
        .Order()
        .ToList();

    var xs = Solve(instructions, ids, p => p.X);
    var ys = Solve(instructions, ids, p => p.Y);

    var index = ids.IndexOf(id);
    var x = (BigInteger)xs[index];
    var y = (BigInteger)ys[index];

    return ((int)x, (int)y);
}

Quotient[] Solve(List<Instruction> instructions, List<string> ids, Func<Point, int> dimension)
{
    var coefficients = Quotient.ZeroMatrix(instructions.Count, ids.Count);
    var result = new Quotient[instructions.Count];

    var indices = ids.Select((id, index) => (Id: id, Index: index)).ToDictionary(x => x.Id, x => x.Index);

    for (int row = 0; row < instructions.Count; row++)
    {
        var equation = instructions[row].GetEquation(dimension);

        foreach (var (id, value) in equation.Coefficients)
        {
            coefficients[row, indices[id]] = value;
        }

        result[row] = equation.Result;
    }

    var solution = Solver.Solve(coefficients, result);

    return solution!;
}

abstract class Instruction
{
    public required string Id { get; set; }

    public abstract Point GetLocation(Dictionary<string, Instruction> lookup);
    public abstract List<string> GetIds();
    public abstract (List<(string Id, Quotient Value)> Coefficients, Quotient Result) GetEquation(Func<Point, int> dimension);

    public static Instruction Parse(string raw)
    {
        var parts = raw.Split(' ');

        switch (parts[2])
        {
            case "at":
                // X is at 123,456
                return new AbsoluteInstruction
                {
                    Id = parts[0],
                    Location = ParsePoint(parts[3])
                };
            case "between":
                // Z is between X and Y
                return new BetweenInstruction
                {
                    Id = parts[0],
                    LeftId = parts[3],
                    RightId = parts[5]
                };
            default:
                // Y is -2,+8 from X
                return new RelativeInstruction
                {
                    Id = parts[0],
                    ParentId = parts[4],
                    Offset = ParsePoint(parts[2])
                };
        }
    }

    protected Point Add(Point a, Point b)
    {
        return (a.X + b.X, a.Y + b.Y);
    }

    protected Point Divide(Point a, int divisor)
    {
        return (a.X / divisor, a.Y / divisor);
    }

    private static Point ParsePoint(string raw)
    {
        var parts = raw.Split(',');

        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }
}

class AbsoluteInstruction : Instruction
{
    public required Point Location { get; set; }

    public override Point GetLocation(Dictionary<string, Instruction> lookup)
    {
        return Location;
    }

    public override List<string> GetIds()
    {
        return [Id];
    }

    public override (List<(string Id, Quotient Value)> Coefficients, Quotient Result) GetEquation(Func<Point, int> dimension)
    {
        return ([(Id, 1)], dimension(Location));
    }
}

class RelativeInstruction : Instruction
{
    public required string ParentId { get; set; }
    public required Point Offset { get; set; }

    public override Point GetLocation(Dictionary<string, Instruction> lookup)
    {
        return Add(lookup[ParentId].GetLocation(lookup), Offset);
    }

    public override List<string> GetIds()
    {
        return [Id, ParentId];
    }

    public override (List<(string Id, Quotient Value)> Coefficients, Quotient Result) GetEquation(Func<Point, int> dimension)
    {
        return ([(Id, 1), (ParentId, -1)], dimension(Offset));
    }
}

class BetweenInstruction : Instruction
{
    public required string LeftId { get; set; }
    public required string RightId { get; set; }

    public override Point GetLocation(Dictionary<string, Instruction> lookup)
    {
        return Divide(Add(lookup[LeftId].GetLocation(lookup), lookup[RightId].GetLocation(lookup)), 2);
    }

    public override List<string> GetIds()
    {
        return [Id, LeftId, RightId];
    }

    public override (List<(string Id, Quotient Value)> Coefficients, Quotient Result) GetEquation(Func<Point, int> dimension)
    {
        return ([(Id, 2), (LeftId, -1), (RightId, -1)], 0);
    }
}
