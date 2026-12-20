using System;
using System.Collections.Generic;
using System.Text;

namespace CourseEnrollment
{
    public class WaitlistManager
    {
        private PriorityQueue<Learner, (DateTime Date, int Age)> waitlist = new();

        public void AddToWaitlist(Learner learner)
        {
            waitlist.Enqueue(
                learner,
                (learner.RegistrationDate, -learner.Age)
            );

            Console.WriteLine($"{learner.Name} added.");
        }

        public void PromoteNext()
        {
            if (waitlist.Count == 0)
            {
                Console.WriteLine("Waitlist is empty.");
                return;
            }

            Learner learner = waitlist.Dequeue();

            Console.WriteLine($"{learner.Name} promoted.");
        }
    }
}
