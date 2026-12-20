
using System;
using System.IO;

namespace CourseEnrollment
{
    public class ExportArchiver
    {
        public static void ArchiveYesterday()
        {
            string exportFolder = "Exports";

            string archiveFolder = Path.Combine(
                "Archive",
                DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"));

            DirectoryInfo archive = new DirectoryInfo(archiveFolder);
            archive.Create();

            string[] files = { "Roster.json", "Roster.csv" };

            foreach (string file in files)
            {
                FileInfo source = new FileInfo(
                    Path.Combine(exportFolder, file));

                if (source.Exists)
                {
                    string destination = Path.Combine(
                        archiveFolder, file);

                    source.MoveTo(destination);

                    Console.WriteLine($"{file} archived successfully.");
                }
                else
                {
                    Console.WriteLine($"{file} not found.");
                }
            }
        }
    }
}
