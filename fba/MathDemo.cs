#!/usr/bin/env dotnet
#:ref Classes/Calculator.cs
 
Console.WriteLine("Calculator Demo");
 
int sum = Calculator.Add(7, 19);
int product = Calculator.Multiply(5, 6);
 
Console.WriteLine($"Sum: {sum}");
Console.WriteLine($"Product: {product}");
