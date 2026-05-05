using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeBook.classes
{
    public class Student : Person
    {
        private string groupNumber;

        public string GroupNumber
        {
            get => groupNumber;
            set => groupNumber = value;
        }
        public Student() { }
        public Student(string s = "", string n = "", string g = "")
            : base(s, n) 
        {
            groupNumber = g;
        }

        public Student(Student other) : base(other)
        {
            this.groupNumber = other.groupNumber;
        }

        public override void Print()
        {
            Console.WriteLine($"[Студент] {surname} {name}, група: {groupNumber}");
        }
        public override string GetStringValue()
        {
            return groupNumber;
        }
    }
}
