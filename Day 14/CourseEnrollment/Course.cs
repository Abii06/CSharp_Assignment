using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Immutable;

namespace CourseEnrollment
{
    public class Course
    {
        public string CourseName { get; set; }

        public ImmutableList<string> Prerequisites { get; }

        public Course(string courseName)
        {
            CourseName = courseName;

            Prerequisites = ImmutableList.Create(
                "Programming Basics",
                "OOP"
            );
        }
    }
}

