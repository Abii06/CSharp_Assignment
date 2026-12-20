using System;
using System.Collections.Generic;
using System.Text;

namespace InsurancePremiumSystem
{
        public class Applicant
        {
            public required string Name { get; init; }
            public required int Age { get; init; }
            public required double Weight { get; init; }
            public required double Height { get; init; }
            public required bool IsSmoker { get; init; }
            public required int PolicyTerm { get; init; }
            public int? PriorClaims { get; init; }
    }
    }

