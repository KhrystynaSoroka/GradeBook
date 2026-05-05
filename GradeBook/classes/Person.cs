using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeBook.classes
{
    public abstract class Person
    {
        protected string surname;
        protected string name;
        public string Surname
        {
            get => surname;
            set => surname = value;
        }

        public string Name
        {
            get => name;
            set => name = value;
        }
        public Person(string s = "", string n = "")
        {
            surname = s;
            name = n;
        }
        public Person() { }
        public Person(Person other)
        {
            this.surname = other.surname;
            this.name = other.name;
        }
        ~Person() { }
        public virtual void Print()
        {
            Console.WriteLine("{0},{1}", surname,name);
        }

        public virtual string GetStringValue()
        {
            return surname;
        }
        public void SetValues(string s, string n)
        {
            surname = s;
            name = n;
        }
       
    }
}
