using Laba_1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Service
{
    internal class ScheduleSC
    {
        private Schedule _schedule;

        public ScheduleSC(Schedule schedule)
        {
            _schedule = schedule;
        }

        public void PrintSchedule()
        {
            foreach (var entry in _schedule.GetEntries())
            {
                // entry — это (Subject, Classroom, DateTime)
                Console.WriteLine($"{entry.Item1.Name} у ауд. {entry.Item2.Number} о {entry.Item3}");
            }
        }
    }
}

