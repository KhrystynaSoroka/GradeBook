using GradeBook.classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GradeBook
{
    public partial class TeacherForm : Form
    {
        private List<Teacher> teachers;
        private BookGrade gradeBook;
        private Teacher selectedTeacher = null;

        public TeacherForm(List<Teacher> teachers, BookGrade gradeBook)
        {
            InitializeComponent();
            this.teachers = teachers;

            this.Load += new EventHandler(TeacherForm_Load);
            this.gradeBook = gradeBook;
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            RefreshGrid();
            ClearInputs();
        }

        private void SetupGrid()
        {
            dgvTeachers.ReadOnly = true;
            dgvTeachers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTeachers.ColumnCount = 3;
            dgvTeachers.Columns[0].Name = "Прізвище";
            dgvTeachers.Columns[1].Name = "Ім'я";
            dgvTeachers.Columns[2].Name = "Посада";
            dgvTeachers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void RefreshGrid()
        {
            dgvTeachers.Rows.Clear();
            foreach (var t in teachers)
            {
                dgvTeachers.Rows.Add(t.Surname, t.Name, t.Position);
            }
        }

        private bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;

            var newTeacher = new Teacher(txtSurname.Text, txtName.Text, txtPosition.Text);
            teachers.Add(newTeacher);

            ClearInputs();
            RefreshGrid();
        }

        private void dgvTeachers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTeachers.SelectedRows.Count > 0)
            {
                int index = dgvTeachers.SelectedRows[0].Index;
                if (index >= 0 && index < teachers.Count)
                {
                    selectedTeacher = teachers[index];
                    txtSurname.Text = selectedTeacher.Surname;
                    txtName.Text = selectedTeacher.Name;
                    txtPosition.Text = selectedTeacher.Position;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTeacher == null || !IsValid())
            {
                MessageBox.Show("Виберіть викладача для оновлення!");
                return;
            }

            selectedTeacher.Surname = txtSurname.Text;
            selectedTeacher.Name = txtName.Text;
            selectedTeacher.Position = txtPosition.Text;

            RefreshGrid();
            ClearInputs();
            MessageBox.Show("Дані викладача оновлено!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTeachers.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Ви впевнені? Видалення викладача призведе до видалення всіх іспитів проведених ним!",
                    "Попередження",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int index = dgvTeachers.SelectedRows[0].Index;
                    Teacher teachersToDelete = teachers[index];
                    this.gradeBook.Exams.RemoveAll(ex => ex.Examiner == teachersToDelete);

                    teachers.RemoveAt(index);

                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtSurname.Clear();
            txtPosition.Clear();
            selectedTeacher = null;
        }



        private void TeacherForm_FormClosed(object sender, FormClosedEventArgs e)
        {
this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}