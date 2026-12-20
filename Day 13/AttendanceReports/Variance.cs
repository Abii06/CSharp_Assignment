using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceReports
{
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }
    }

    public class Student : Person
    {
        public Student(string name) : base(name)
        {
        }
    }

    public class Variance
    {
        public static void DemonstrateCovariance()
        {
            IEnumerable<Student> students = new Student[]
            {
                new Student("Abi"),
                new Student("Arun")
            };

            // Covariance
            IEnumerable<Person> people = students;

            Console.WriteLine("===== COVARIANCE =====");

            foreach (Person person in people)
            {
                Console.WriteLine(person.Name);
            }
        }


        public static void DemonstrateContravariance()
        {
            Action<Person> personHandler = person =>
            {
                Console.WriteLine($"Processing: {person.Name}");
            };

            // Contravariance
            Action<Student> studentHandler = personHandler;

            Console.WriteLine("\n===== CONTRAVARIANCE =====");

            studentHandler(new Student("Abi"));
        }

    }
}

