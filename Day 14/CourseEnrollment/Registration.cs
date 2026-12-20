using System;
using System.Collections.Generic;
using System.Text;

namespace CourseEnrollment
{
    public class Registration
    {
        public static void RemoveDuplicates(List<Learner> learners)
        {
            HashSet<string> names = new HashSet<string>();

            int removed = 0;

            learners.RemoveAll(learner =>
            {
                if (!names.Add(learner.Name))
                {
                    removed++;
                    return true;
                }

                return false;
            });

            Console.WriteLine("Duplicates removed: " + removed);
        }
    }
}

