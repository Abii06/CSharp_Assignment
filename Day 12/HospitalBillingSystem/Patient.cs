using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace HospitalBillingSystem
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }

        public Patient(int patientId, string name, int age)
        : this(patientId, name, age, "Not specified")
        {
        }

        public Patient(int patientId, string name, int age, string address)
        {
            PatientId = patientId;
            Name = name;
            Age = age;
            Address = address;
        }
    }
}
