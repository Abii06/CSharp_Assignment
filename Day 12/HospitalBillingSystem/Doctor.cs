using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Doctor(int doctorId, string name, string specialization)
        {
            DoctorId = doctorId;
            Name = name;
            Specialization = specialization;
        }
    }
}
