using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeBook.classes
{
    public class Teacher : Person
    {
        private string position;
        public string Position
        {
            get => position;
            set => position = value;
        }
        public Teacher() { }
        public Teacher(string s = "", string n = "", string p = "")
            : base(s, n)
        {
            position = p;
        }
        public Teacher(Teacher other) : base(other)
        {
            this.position = other.position;
        }

        public override void Print()
        {
            Console.WriteLine($"[Викладач] {surname} {name}, посада: {position}");
        }
        public override string GetStringValue()
        {
            return position;
        }
    }
}
