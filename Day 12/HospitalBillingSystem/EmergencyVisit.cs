using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public class EmergencyVisit : Visit
    {
        public double EmergencyFee { get; set; }
        public double TreatmentCharges { get; set; }

        private EmergencyVisit(
    int visitId,
    double emergencyFee,
    double treatmentCharges,
    Patient patient,
    Doctor doctor)
    : base(visitId, patient, doctor)
        {
            EmergencyFee = emergencyFee;
            TreatmentCharges = treatmentCharges;
        }

        public static EmergencyVisit Create(
            int visitId,
            double emergencyFee,
            double treatmentCharges,
            Patient patient,
            Doctor doctor)
        {
            return new EmergencyVisit(
                visitId, emergencyFee, treatmentCharges, patient, doctor);
        }

        public override double CalculateBill()
        {
            return EmergencyFee + TreatmentCharges;
        }
    }
}
