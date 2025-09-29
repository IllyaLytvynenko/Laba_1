using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Schedule
    {
        private List<(Subject subject, Classroom room, DateTime time)> _entries;

        public Schedule()
        {
            _entries = new List<(Subject, Classroom, DateTime)>();
        }

        public void AddEntry(Subject subject, Classroom room, DateTime time)
        {
            _entries.Add((subject, room, time));
        }

        public IEnumerable<(Subject, Classroom, DateTime)> GetEntries()
        {
            return _entries;
        }
    }
}
