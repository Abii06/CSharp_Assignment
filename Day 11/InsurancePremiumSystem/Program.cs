
using InsurancePremiumSystem;

class Program
{
    static void Main(string[] args)
    {

        // BMI Classification
        Console.WriteLine("\n--- BMI CLASSIFICATION ---");

        double weight = 60;
        double height = 1.65;

        double bmi = BMIClassifier.CalculateBMI(weight, height);

        string category = BMIClassifier.ClassifyBMI(bmi);

        Console.WriteLine($"Weight: {weight} kg");
        Console.WriteLine($"Height: {height} m");
        Console.WriteLine($"BMI: {bmi:F2}");
        Console.WriteLine($"Category: {category}");

        // 1. Read command-line arguments
        string fileName = args.Length > 0
            ? args[0]
            : "applicants";

        bool validationMode = false;

        if (args.Length > 1)
        {
            if (!bool.TryParse(args[1], out validationMode))
            {
                Console.WriteLine(
                    "Invalid validation mode. Use true or false."
                );
                return;
            }
        }

        // 2. Display application information

        Console.WriteLine($"Batch File: {fileName}");
        Console.WriteLine($"Validation Mode: {validationMode}");

        // 3. Process eight applicants
        Console.WriteLine("\n--- APPLICANT PROCESSING ---");

        ApplicantBatch.ProcessApplicants(fileName, validationMode);

        // 4. Demonstrate nullable operators
        Console.WriteLine("\n--- NULLABLE OPERATORS ---");

        int? priorClaims = null;

        int claims = priorClaims ?? 0;

        Console.WriteLine($"Claims using ?? : {claims}");

        priorClaims ??= 1;

        Console.WriteLine($"Claims using ??= : {priorClaims}");

        // 5. Demonstrate class and record
        Console.WriteLine("\n--- CLASS AND RECORD COMPARISON ---");

        Applicant applicant = new Applicant
        {
            Name = "Abi",
            Age = 22,
            Weight = 60,
            Height = 1.65,
            IsSmoker = false,
            PolicyTerm = 20,
            PriorClaims = 0
        };

        ApplicantRecord applicantRecord = new ApplicantRecord
        {
            Name = "Abi",
            Age = 22,
            Weight = 60,
            Height = 1.65,
            IsSmoker = false,
            PolicyTerm = 20,
            PriorClaims = 0
        };

        Console.WriteLine("Class Output:");
        Console.WriteLine(applicant);

        Console.WriteLine("\nRecord Output:");
        Console.WriteLine(applicantRecord);

        // 6. Demonstrate value type copying
        Console.WriteLine("\n--- STRUCT COPYING ---");

        ApplicantData a1 = new ApplicantData
        {
            Age = 22,
            BMI = 22.5
        };

        ApplicantData a2 = a1;

        a2.Age = 30;
        a2.BMI = 30.5;

        Console.WriteLine($"A1: {a1.Age}, {a1.BMI}");
        Console.WriteLine($"A2: {a2.Age}, {a2.BMI}");

        // 7. Demonstrate reference type copying
        Console.WriteLine("\n--- CLASS COPYING ---");

        ApplicantInfo c1 = new ApplicantInfo
        {
            Age = 22,
            BMI = 22.5
        };

        ApplicantInfo c2 = c1;

        c2.Age = 30;
        c2.BMI = 30.5;

        Console.WriteLine($"C1: {c1.Age}, {c1.BMI}");
        Console.WriteLine($"C2: {c2.Age}, {c2.BMI}");
    }
}
