using GradeBook.classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using System.ComponentModel;

namespace GradeBook
{
    public partial class AddExamForm : Form
    {
        private List<Student> students;
        private List<Teacher> teachers;
        private BookGrade gradeBook;
        private Exam selectedExam = null;

        public AddExamForm(List<Student> students, List<Teacher> teachers, BookGrade gradeBook)
        {
            InitializeComponent();

            this.students = students;
            this.teachers = teachers;
            this.gradeBook = gradeBook;

            this.Load += new EventHandler(AddExamForm_Load);
        }

        private void ConfigureComboBoxes()
        {

            cmbStudents.DataSource = null;
            cmbStudents.DataSource = new BindingList<Student>(students);
            cmbStudents.DisplayMember = "Surname";

            cmbTeachers.DataSource = null;
            cmbTeachers.DataSource = new BindingList<Teacher>(teachers);
            cmbTeachers.DisplayMember = "Surname";

            cmbStudents.SelectedIndex = -1;
            cmbTeachers.SelectedIndex = -1;
        }

        private void SetupGrid()
        {
            dgvExamsForm.ReadOnly = true;
            dgvExamsForm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExamsForm.ColumnCount = 4;
            dgvExamsForm.Columns[0].Name = "Предмет";
            dgvExamsForm.Columns[1].Name = "Студент";
            dgvExamsForm.Columns[2].Name = "Викладач";
            dgvExamsForm.Columns[3].Name = "Оцінка";
            dgvExamsForm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshGrid()
        {
            dgvExamsForm.Rows.Clear();
            foreach (var ex in gradeBook.Exams)
            {
                dgvExamsForm.Rows.Add(
                    ex.SubjectName,
                    ex.Student?.Surname ?? "—",
                    ex.Examiner?.Surname ?? "—",
                    ex.Grade
                );
            }
        }

        private void ClearInputs()
        {
            txtSubject.Clear();
            numHours.Value = 0;
            numGrade.Value = 0;
            dtpDate.Value = DateTime.Now;
            cmbStudents.SelectedIndex = -1;
            cmbTeachers.SelectedIndex = -1;
            selectedExam = null;
        }

        private bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) ||
                cmbStudents.SelectedItem == null ||
                cmbTeachers.SelectedItem == null)
            {
                MessageBox.Show("Заповніть назву предмета та виберіть студента/викладача!");
                return false;
            }
            return true;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) || cmbStudents.SelectedItem == null)
            {
                MessageBox.Show("Заповніть дані!");
                return;
            }

            Exam newExam = new Exam
            {
                SubjectName = txtSubject.Text,
                Hours = (int)numHours.Value,
                Student = (Student)cmbStudents.SelectedItem,
                Examiner = (Teacher)cmbTeachers.SelectedItem,
                Date = dtpDate.Value,
                Grade = (int)numGrade.Value
            };

            gradeBook.AddExam(newExam);
            RefreshGrid();
            ClearInputs();
        }

        private void dgvExamsForm_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvExamsForm.SelectedRows.Count > 0)
            {
                int index = dgvExamsForm.SelectedRows[0].Index;
                if (index >= 0 && index < gradeBook.Exams.Count)
                {
                        selectedExam = gradeBook.Exams[index];

                    txtSubject.Text = selectedExam.SubjectName;
                    numHours.Value = selectedExam.Hours;
                    numGrade.Value = selectedExam.Grade;
                    dtpDate.Value = selectedExam.Date;

                    cmbStudents.SelectedItem = students.FirstOrDefault(s => s.Surname == selectedExam.Student?.Surname);
                    cmbTeachers.SelectedItem = teachers.FirstOrDefault(t => t.Surname == selectedExam.Examiner?.Surname);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedExam == null || !IsValid()) return;

            selectedExam.SubjectName = txtSubject.Text;
            selectedExam.Hours = (int)numHours.Value;
            selectedExam.Student = (Student)cmbStudents.SelectedItem;
            selectedExam.Examiner = (Teacher)cmbTeachers.SelectedItem;
            selectedExam.Date = dtpDate.Value;
            selectedExam.Grade = (int)numGrade.Value;

            RefreshGrid();
            ClearInputs();
            MessageBox.Show("Дані іспиту оновлено!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExamsForm.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Ви впевнені, що хочете видалити цей іспит?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int index = dgvExamsForm.SelectedRows[0].Index;
                    gradeBook.Exams.RemoveAt(index);
                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (StudentForm form = new StudentForm(students, gradeBook))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ConfigureComboBoxes();
                }
            }
            RefreshGrid();
        }

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            using (TeacherForm form = new TeacherForm(teachers, gradeBook))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ConfigureComboBoxes();
                }
            }
            RefreshGrid();
        }

        private void AddExamForm_Load(object sender, EventArgs e)
        {
            ConfigureComboBoxes();
            SetupGrid();
            RefreshGrid();
            ClearInputs();
        }

        private void AddExamForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }
    }
}