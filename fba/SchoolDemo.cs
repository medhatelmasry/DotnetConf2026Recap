#!/usr/bin/env dotnet
#:include Classes/Student.cs
#:package Spectre.Console@0.57.2

using Spectre.Console;

var students = new List<Student> {
    new Student { Id = 1, Name = "Alice", Grade = 85, DateOfBirth = new DateOnly(2005, 5, 15) },
    new Student { Id = 2, Name = "Bob", Grade = 45, DateOfBirth = new DateOnly(2006, 8, 22) },
    new Student { Id = 3, Name = "Charlie", Grade = 92, DateOfBirth = new DateOnly(2004, 12, 3) }
};

var table = new Table();
table.AddColumn("Name");
table.AddColumn("Age");
table.AddColumn("Grade");
table.AddColumn("Result");

foreach (var student in students)
{
    var result = student.IsPassing() ? "[green]Pass[/]" : "[red]Fail[/]";

    table.AddRow(
        Markup.Escape(student.Name),
        Markup.Escape(student.AgeDescription()),
        student.Grade.ToString(),
        result
    );
}

AnsiConsole.Write(table);
