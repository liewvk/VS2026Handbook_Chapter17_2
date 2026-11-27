using System;
using System.Linq;
var values = new decimal[] { 125m, 230m, 90m };
Console.WriteLine($"Total: {values.Sum():F2}");
Console.WriteLine($"Average: {values.Average():F2}");
foreach (var value in values.Where(v => v > 100m))
    Console.WriteLine($"Above threshold: {value:F2}");

