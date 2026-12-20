using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public class OutpatientVisit : Visit
    {
        public double ConsultationFee { get; set; }
        public double TestCharges { get; set; }

        private OutpatientVisit(
    int visitId,
    double consultationFee,
    double testCharges,
    Patient patient,
    Doctor doctor)
    : base(visitId, patient, doctor)
        {
            ConsultationFee = consultationFee;
            TestCharges = testCharges;
        }

        public static OutpatientVisit Create(
    int visitId,
    double consultationFee,
    double testCharges,
    Patient patient,
    Doctor doctor)
        {
            return new OutpatientVisit(
                visitId, consultationFee, testCharges, patient, doctor);
        }

        public override double CalculateBill()
        {
            return ConsultationFee + TestCharges;
        }
    }
}
