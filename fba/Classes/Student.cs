#:package Humanizer.Core@3.0.10

using Humanizer;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public double Grade { get; set; }

    public int Age()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - DateOfBirth.Year;
        if (DateOfBirth > today.AddYears(-age)) age--;
        return age;
    }

    public string AgeDescription() => "year".ToQuantity(Age());

    public bool IsPassing() => Grade >= 50;
}
