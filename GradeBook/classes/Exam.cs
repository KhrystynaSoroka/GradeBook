using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeBook.classes
{
    public class Exam
    {
        private string subjectName;
        private int hours;
        private DateTime date;
        private int grade;
        private Teacher examiner;
        private Student student;
        public Exam() { }
        public string SubjectName { get => subjectName; set => subjectName = value; }
        public int Hours { get => hours; set => hours = value; }
        public DateTime Date { get => date; set => date = value; }
        public int Grade { get => grade; set => grade = value; }
        public Teacher Examiner { get => examiner; set => examiner = value; }
        public Student Student { get => student; set => student = value; }
        public Exam(string subject = "", int h = 0, DateTime d = default, int g = 0,
                    Teacher t = null, Student s = null)
        {
            subjectName = subject;
            hours = h;
            date = d;
            grade = g;
            examiner = t;
            student = s;
        }
        public Exam(Exam other)
        {
            this.subjectName = other.subjectName;
            this.hours = other.hours;
            this.date = other.date;
            this.grade = other.grade;
            this.examiner = other.examiner;
            this.student = other.student;
        }

        public void Print()
        {
            Console.WriteLine($"Предмет: {subjectName} | Дата: {date.ToShortDateString()}");
            Console.WriteLine($"Тривалість: {hours} год. | Оцінка: {grade}");
            if (student != null)
                Console.WriteLine($"Студент: {student.Surname} {student.Name}");
            if (examiner != null)
                Console.WriteLine($"Прийняв: {examiner.Surname} ({examiner.Position})");
        }
        public void SetValues(string subject, int g)
        {
            subjectName = subject;
            grade = g;
        }
        public override string ToString()
        {
            
            return $"{subjectName} - {student.Surname}: {grade} ({date.ToShortDateString()})";
        }
    }
}
