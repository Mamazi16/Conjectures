using TestingConjectures;
using static TestingConjectures.RangeProcessor;

Console.WriteLine("enter 2 positive integer number :");
string? input01 = Console.ReadLine();
if (!int.TryParse(input01, out int start))
{
    Console.WriteLine("invalid input!"); return;
}
string? input02 = Console.ReadLine();
if (!int.TryParse(input02, out int end))
{
    Console.WriteLine("invalid input!"); return;
}
if (start < 0 || end < 0)
{
    Console.WriteLine("invalid input!"); return;
}
if (end == start)
{
    Console.WriteLine("both of numbers cannot be the same!"); return;
}


var evens = new EvenRangeProcessor(start, end);
Console.WriteLine($"even numbers from {start} to {end} :");
Console.WriteLine(string.Join(", ", evens.Results));

Console.WriteLine("<----------------->");

var odds = new OddRangeProcessor(start, end);
Console.WriteLine($"odd numbers from {start} to {end} :");
Console.WriteLine(string.Join(", ", odds.Results));

Console.WriteLine("<----------------->");

var primes = new PrimeRangeProcessor(start, end);
Console.WriteLine($"prime numbers from {start} to {end} :");
Console.WriteLine(string.Join(", ", primes.Results));

Console.WriteLine("<----------------->");

var goldbach = new GoldbachProcessor(start, end);
Console.WriteLine($"testing Goldbach's conjecture from {start} to {end} :");
foreach (var res in goldbach.Results)
    Console.WriteLine(res);


Console.WriteLine("<----------------->");

var lemoine = new LemoineProcessor(start,end);
Console.WriteLine($"testing Lemoine's conjecture from {start} to {end} :");
foreach (var res in lemoine.Results) 
    Console.WriteLine(res);


