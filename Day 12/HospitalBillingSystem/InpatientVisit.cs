using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public class InpatientVisit : Visit
    {
        public double RoomCharge { get; set; }
        public int Days { get; set; }
        public double DoctorFee { get; set; }

        private InpatientVisit(
    int visitId,
    double roomCharge,
    int days,
    double doctorFee,
    Patient patient,
    Doctor doctor)
    : base(visitId, patient, doctor)
        {
            RoomCharge = roomCharge;
            Days = days;
            DoctorFee = doctorFee;
        }

        public static InpatientVisit Create(
            int visitId,
            double roomCharge,
            int days,
            double doctorFee,
            Patient patient,
            Doctor doctor)
        {
            return new InpatientVisit(
                visitId, roomCharge, days, doctorFee, patient, doctor);
        }

        public override double CalculateBill()
        {
            return (RoomCharge * Days) + DoctorFee;
        }
    }
}
