using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace GradeBook.classes
{

    public class BookGrade
    {
        public string StudentName { get; set; } = "";
        public string BookID { get; set; } = "";
        public string Group { get; set; } = "";

        public List<Exam> Exams { get; set; } = new List<Exam>();

        public BookGrade() { }

        public void AddExam(Exam e) => Exams.Add(e);

        public void Clear() => Exams.Clear();

        public void SaveToFile(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(this, options);
            File.WriteAllText(filePath, jsonString);
        }

        public static BookGrade LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return new BookGrade();

            try
            {
                string jsonString = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<BookGrade>(jsonString) ?? new BookGrade();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка JSON: " + ex.Message);
                return new BookGrade();
            }
        }
    }
}