using System;
using System.Collections.Generic;
using System.Text;


namespace CourseEnrollment
{
    public class Learner
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string CourseName { get; set; }
        public double Score { get; set; }

        public Learner(string name, int age, DateTime registrationDate,
            string courseName = "", double score = 0)
        {
            Name = name;
            Age = age;
            RegistrationDate = registrationDate;
            CourseName = courseName;
            Score = score;
        }
    }
}


