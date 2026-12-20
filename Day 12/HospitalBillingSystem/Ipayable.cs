using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public interface IPayable
    {
        void Pay(double amount);
    }
}
