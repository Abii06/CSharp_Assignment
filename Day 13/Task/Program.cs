using System;

#region Extension Methods Testing
Console.WriteLine("Classic Extension Methods");
Console.WriteLine(ClassicVersion.ClassicIntExtensions.IsEven(12));
Console.WriteLine(ClassicVersion.ClassicIntExtensions.Square(5));

Console.WriteLine("\nC# 14 Extension Blocks");
Console.WriteLine((-4).IsPositivenum);
Console.WriteLine(12.IsEven());
Console.WriteLine(5.Square());
Console.WriteLine(int.Random10());
#endregion

#region Partial Class Testing
Product p = new Product();
p.Name = "Laptop";
p.Price = 55000;
p.Show();
#endregion

#region Static Class Testing
Console.WriteLine(IdGenerator.Next("EMP"));
Console.WriteLine(IdGenerator.Next("EMP"));
Console.WriteLine(IdGenerator.Next("EMP"));
Console.WriteLine(IdGenerator.Next("EMP"));
Console.WriteLine(IdGenerator.Next("EMP"));
#endregion

#region Array Spread Operator
int[] week1 = [10, 20];
int[] week2 = [30, 40, 50];
int[] month = [.. week1, .. week2, 60];
Console.WriteLine("Month Array:");
foreach (int num in month)
{
    Console.WriteLine(num);
}
Console.WriteLine($"Count: {month.Length}");
Console.WriteLine($"Sum: {month.Sum()}");
#endregion