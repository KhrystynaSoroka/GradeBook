using GradeBook.classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.ComponentModel;

namespace GradeBook
{
    public partial class StudentForm : Form
    {
        private List<Student> students;
        private Student selectedStudent = null;
        private BookGrade gradeBook;

        public StudentForm(List<Student> students, BookGrade gradeBook)
        {
            InitializeComponent();
            this.students = students;

            this.Load += new EventHandler(StudentForm_Load);
            this.gradeBook = gradeBook;
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            RefreshGrid();
            ClearInputs();
        }

        private void SetupGrid()
        {
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.ColumnCount = 3;
            dgvStudents.Columns[0].Name = "Прізвище";
            dgvStudents.Columns[1].Name = "Ім'я";
            dgvStudents.Columns[2].Name = "Група";
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshGrid()
        {
            dgvStudents.Rows.Clear();
            foreach (var s in students)
            {
                dgvStudents.Rows.Add(s.Surname, s.Name, s.GroupNumber);
            }
        }

        private bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtGroup.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;

            var newStudent = new Student(txtSurname.Text, txtName.Text, txtGroup.Text);
            students.Add(newStudent);

            ClearInputs();
            RefreshGrid();
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int index = dgvStudents.SelectedRows[0].Index;

                if (index >= 0 && index < students.Count)
                {
                    selectedStudent = students[index];

                    txtSurname.Text = selectedStudent.Surname;
                    txtName.Text = selectedStudent.Name;
                    txtGroup.Text = selectedStudent.GroupNumber;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudent == null)
            {
                MessageBox.Show("Спочатку виберіть студента в таблиці!");
                return;
            }

            if (!IsValid()) return;

            selectedStudent.Surname = txtSurname.Text;
            selectedStudent.Name = txtName.Text;
            selectedStudent.GroupNumber = txtGroup.Text;

            RefreshGrid();
            ClearInputs();
            MessageBox.Show("Дані успішно змінено!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Ви впевнені? Видалення студента призведе до видалення всіх його оцінок!",
                    "Попередження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int index = dgvStudents.SelectedRows[0].Index;
                    Student studentToDelete = students[index];
                    this.gradeBook.Exams.RemoveAll(ex => ex.Student == studentToDelete);
                    students.RemoveAt(index);

                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtSurname.Clear();
            txtGroup.Clear();
            selectedStudent = null;
        }

        private void btnSaveAndClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void StudentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }
    }
}