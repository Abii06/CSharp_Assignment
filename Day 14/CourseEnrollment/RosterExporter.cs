
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace CourseEnrollment
{
    public class RosterExporter
    {
        public static void ExportJson(List<Learner> learners)
        {
            string json = JsonSerializer.Serialize(
                learners,
                RosterJsonContext.Default.ListLearner);

            File.WriteAllText("Roster.json", json);

            Console.WriteLine("JSON exported successfully.");
        }

        public static void ExportCsv(List<Learner> learners)
        {
            using StreamWriter writer = new StreamWriter("Roster.csv");

            writer.WriteLine("Name,Age,CourseName,Score,RegistrationDate");

            foreach (Learner learner in learners)
            {
                writer.WriteLine(
                    $"{Escape(learner.Name)}," +
                    $"{learner.Age}," +
                    $"{Escape(learner.CourseName)}," +
                    $"{learner.Score.ToString(CultureInfo.InvariantCulture)}," +
                    $"{learner.RegistrationDate:yyyy-MM-dd}");
            }

            Console.WriteLine("CSV exported successfully.");
        }

        private static string Escape(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
