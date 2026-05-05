using GradeBook.classes;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;




namespace GradeBook
{
    public partial class Form1 : Form
    {
        private List<Student> studentBase = new List<Student>();
        private List<Teacher> teacherBase = new List<Teacher>();
        private BookGrade myGradeBook = new BookGrade();

        private bool isDataChanged = false;

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
            //LoadAllData();
        }

        private void SetupDataGridView()
        {
            dgvExams.Rows.Clear();
            dgvExams.ColumnCount = 6;
            dgvExams.Columns[0].Name = "Предмет";
            dgvExams.Columns[1].Name = "Студент";
            dgvExams.Columns[2].Name = "Група";
            dgvExams.Columns[3].Name = "Викладач";
            dgvExams.Columns[4].Name = "Оцінка";
            dgvExams.Columns[5].Name = "Дата";
            dgvExams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadAllData()
        {
            try
            {
                if (File.Exists("students.json"))
                {
                    string json = File.ReadAllText("students.json");
                    //studentBase = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                    List<Student> deserializer =JsonSerializer.Deserialize<List<Student>>(json);
                    studentBase = deserializer;
                }

                if (File.Exists("teachers.json"))
                {
                    string json = File.ReadAllText("teachers.json");
                    teacherBase = JsonSerializer.Deserialize<List<Teacher>>(json) ?? new List<Teacher>();
                }

                myGradeBook = BookGrade.LoadFromFile("gradebook.json");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження: " + ex.Message);
            }
        }

        private void SaveAllToDisk()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText("students.json", JsonSerializer.Serialize(studentBase, options));
                File.WriteAllText("teachers.json", JsonSerializer.Serialize(teacherBase, options));
                myGradeBook.SaveToFile("gradebook.json");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message);
            }
        }

        private void RefreshGrid()
        {
            dgvExams.Rows.Clear();
            if (myGradeBook.Exams == null) return;

            foreach (var ex in myGradeBook.Exams)
            {
                dgvExams.Rows.Add(
                    ex.SubjectName,
                    ex.Student?.Surname,
                    ex.Student?.GroupNumber,
                    ex.Examiner?.Surname,
                    ex.Grade,
                    ex.Date.ToShortDateString()
                );
            }
        }

        private void студентиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (StudentForm form = new StudentForm(studentBase, myGradeBook))
            {
 
                if (form.ShowDialog() == DialogResult.OK)
                {
                    isDataChanged = true;
                    SaveAllToDisk(); 
                    RefreshGrid();  
                    MessageBox.Show("Зміни збережено у файли!");
                }
            }
        }

        private void викладачіToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (TeacherForm form = new TeacherForm(teacherBase, myGradeBook))
            {
                form.ShowDialog();
                isDataChanged = true;
                SaveAllToDisk();
                RefreshGrid();
            }
        }

        private void екзамениToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (studentBase.Count == 0 || teacherBase.Count == 0)
            {
                MessageBox.Show("Спочатку заповніть бази студентів та викладачів!");
                return;
            }

            using (AddExamForm form = new AddExamForm(studentBase, teacherBase, myGradeBook))
            {
                form.ShowDialog();
                isDataChanged = true;
                //SaveAllToDisk();
                RefreshGrid();
            }
        }

        private void зберегтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAllToDisk();
            isDataChanged = false;
            MessageBox.Show("Всі дані збережено!");
        }

        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAllToDisk();
            this.Close();
        }
        private void відкритиToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            LoadAllData();
            MessageBox.Show("Дані успішно оновлено з файлів!");
        }

        private void зберегтиЯкPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportToPDF(dgvExams);
        }



        private void ExportToPDF(DataGridView dataGridView)
        {
            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту.", "Інформація");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF файли (*.pdf)|*.pdf";
                sfd.FileName = "Звіт_Оцінки.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Document document = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
                        PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(sfd.FileName, FileMode.Create));

                        document.Open();
                        string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                        BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                        iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.WHITE);
                        iTextSharp.text.Font cellFont = new iTextSharp.text.Font(bf, 9, iTextSharp.text.Font.NORMAL);

                        Paragraph title = new Paragraph("Відомість успішності", titleFont);
                        title.Alignment = Element.ALIGN_CENTER;
                        title.SpacingAfter = 15f;
                        document.Add(title);

                        PdfPTable pdfTable = new PdfPTable(dataGridView.ColumnCount);
                        pdfTable.WidthPercentage = 100;
                        foreach (DataGridViewColumn column in dataGridView.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, headerFont));
                            cell.BackgroundColor = new BaseColor(52, 152, 219); 
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.Padding = 5;
                            pdfTable.AddCell(cell);
                        }

                        foreach (DataGridViewRow row in dataGridView.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    PdfPCell pdfCell = new PdfPCell(new Phrase(cell.Value?.ToString() ?? "", cellFont));
                                    pdfCell.Padding = 3;
                                    pdfTable.AddCell(pdfCell);
                                }
                            }
                        }

                        document.Add(pdfTable);
                        document.Close();
                        MessageBox.Show("PDF файл успішно створено!", "Успіх");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка при створенні PDF: " + ex.Message);
                    }
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isDataChanged) return;
            DialogResult result = MessageBox.Show(
                "У вас є незбережені зміни. Бажаєте зберегти їх перед виходом?",
                "Збереження даних",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SaveAllToDisk(); 
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true; 
            }
        }

 


        private void FilterGrid(string searchText)
        {
            dgvExams.Rows.Clear();

            if (myGradeBook.Exams == null) return;

            string search = searchText.ToLower().Trim();

            foreach (var ex in myGradeBook.Exams)
            {
                string subject = ex.SubjectName?.ToLower() ?? "";
                string student = ex.Student?.Surname?.ToLower() ?? "";
                string teacher = ex.Examiner?.Surname?.ToLower() ?? "";
                string group = ex.Student?.GroupNumber?.ToLower() ?? "";

                string grade = ex.Grade.ToString();
                string date = ex.Date.ToShortDateString(); 
                if (string.IsNullOrEmpty(search) ||
                    subject.Contains(search) ||
                    student.Contains(search) ||
                    teacher.Contains(search) ||
                    group.Contains(search) ||
                    grade.Contains(search) || 
                    date.Contains(search))    
                {
                    dgvExams.Rows.Add(
                        ex.SubjectName,
                        ex.Student?.Surname ?? "—",
                        ex.Student?.GroupNumber ?? "—",
                        ex.Examiner?.Surname ?? "—",
                        ex.Grade,
                        ex.Date.ToShortDateString()
                    );
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            FilterGrid(textBox1.Text);
        }

        private void рейтингСтудентівЗаГрупамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (myGradeBook.Exams == null || myGradeBook.Exams.Count == 0)
            {
                MessageBox.Show("Немає даних для аналізу.");
                return;
            }

            Dictionary<string, double> sums = new Dictionary<string, double>();
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (var ex in myGradeBook.Exams)
            {
                if (ex.Student == null) continue;

                string group = ex.Student.GroupNumber;
                if (sums.ContainsKey(group))
                {
                    sums[group] += ex.Grade;
                    counts[group] += 1;
                }
                else
                {
                    sums[group] = ex.Grade;
                    counts[group] = 1;
                }
            }

            List<string> results = new List<string>();
            foreach (string group in sums.Keys)
            {
                double average = sums[group] / counts[group];
                results.Add(string.Format("{0:F2} - Група: {1}", average, group));
            }

            results.Sort();
            results.Reverse();

            string report = "Рейтинг груп за середнім балом:\n\n";
            foreach (string line in results)
            {
                report += line + "\n";
            }

            MessageBox.Show(report, "Звіт");
        }

        private void кількістьПроведенихІспитівВикладачамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (myGradeBook.Exams == null || myGradeBook.Exams.Count == 0)
            {
                MessageBox.Show("Дані відсутні.");
                return;
            }

            Dictionary<string, int> stats = new Dictionary<string, int>();

            foreach (var ex in myGradeBook.Exams)
            {
                if (ex.Examiner == null) continue;

                string teacher = ex.Examiner.Surname;
                if (stats.ContainsKey(teacher))
                {
                    stats[teacher]++;
                }
                else
                {
                    stats[teacher] = 1;
                }
            }

            string report = "Кількість іспитів за викладачами:\n\n";
            foreach (var entry in stats)
            {
                report += "Викладач: " + entry.Key + " — Іспитів: " + entry.Value + "\n";
            }

            MessageBox.Show(report, "Звіт");
        }
    }
}