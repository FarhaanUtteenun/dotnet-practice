// See https://aka.ms/new-console-template for more information
using dotnet_practice.Day01;

TwoSum twoSum = new TwoSum();

var result = twoSum.CalculateSum(new int[] { 2, 7, 11, 15 }, 9);
Console.WriteLine($"[{string.Join(", ", result)}]");

