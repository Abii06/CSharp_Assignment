
using System;
using System.Collections.Generic;
using CourseEnrollment;

class Program
{
    static void Main(string[] args)
    {
        // TASK 1: PRIORITY QUEUE

        Console.WriteLine("===== TASK 1: WAITLIST =====");

        WaitlistManager manager = new WaitlistManager();

        manager.AddToWaitlist(
            new Learner("Abi", 22, new DateTime(2026, 12, 1)));

        manager.AddToWaitlist(
            new Learner("Arun", 25, new DateTime(2026, 12, 2)));

        manager.AddToWaitlist(
            new Learner("Priya", 28, new DateTime(2026, 12, 1)));

        manager.AddToWaitlist(
            new Learner("Kiran", 24, new DateTime(2026, 12, 3)));

        Console.WriteLine("\nPromotion Order:");

        manager.PromoteNext();
        manager.PromoteNext();
        manager.PromoteNext();
        manager.PromoteNext();


        // TASK 2: HASHSET AND IMMUTABLELIST

        Console.WriteLine("\n===== TASK 2: DUPLICATE REMOVAL =====");

        List<Learner> learners = new List<Learner>
        {
            new Learner("Abi", 22, DateTime.Today, "CSharp", 90),
            new Learner("Arun", 25, DateTime.Today, "SQL", 85),
            new Learner("Abi", 22, DateTime.Today, "CSharp", 90),
            new Learner("Priya", 28, DateTime.Today, "CSharp", 95),
            new Learner("Arun", 25, DateTime.Today, "SQL", 85)
        };

        Registration.RemoveDuplicates(learners);

        Console.WriteLine("\nUnique Learners:");

        foreach (Learner learner in learners)
        {
            Console.WriteLine(learner.Name);
        }

        Course course = new Course("CSharp");

        Console.WriteLine("\nPrerequisite Courses:");

        foreach (string prerequisite in course.Prerequisites)
        {
            Console.WriteLine(prerequisite);
        }


        // TASK 3: CUSTOM COMPARER AND LINQ SORTING

        Console.WriteLine("\n===== TASK 3: ROSTER SORTING =====");

        learners.Sort(new RosterComparer());

        Console.WriteLine("\nList.Sort():");

        foreach (Learner learner in learners)
        {
            Console.WriteLine(
                $"{learner.CourseName} - {learner.Score} - {learner.Name}");
        }

        Console.WriteLine("\nLINQ OrderBy():");

        var sortedLearners = learners
            .OrderBy(l => l.CourseName)
            .ThenByDescending(l => l.Score)
            .ThenBy(l => l.Name);

        foreach (Learner learner in sortedLearners)
        {
            Console.WriteLine(
                $"{learner.CourseName} - {learner.Score} - {learner.Name}");
        }


        // TASK 4: JSON AND CSV EXPORT

        Console.WriteLine("\n===== TASK 4: EXPORT =====");

        RosterExporter.ExportJson(learners);
        RosterExporter.ExportCsv(learners);


        // TASK 5: ARCHIVE EXPORTS

        Console.WriteLine("\n===== TASK 5: ARCHIVING =====");

        ExportArchiver.ArchiveYesterday();
    }
}
