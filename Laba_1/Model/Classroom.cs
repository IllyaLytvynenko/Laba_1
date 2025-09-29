using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Model
{
    internal class Classroom
    {
        private int _number;
        private int _capacity;

        public int Number => _number;
        public int Capacity => _capacity;

        public Classroom(int number, int capacity)
        {
            _number = number;
            _capacity = capacity;
        }
    }
}
