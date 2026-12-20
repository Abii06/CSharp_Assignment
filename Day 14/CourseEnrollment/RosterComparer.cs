using System.Collections.Generic;

namespace CourseEnrollment
{
    public class RosterComparer : IComparer<Learner>
    {
        public int Compare(Learner? x, Learner? y)
        {
            int result = string.Compare(
                x?.CourseName, y?.CourseName,
                StringComparison.OrdinalIgnoreCase);

            if (result != 0)
                return result;

            result = y!.Score.CompareTo(x!.Score);

            if (result != 0)
                return result;

            return string.Compare(
                x.Name, y.Name,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}