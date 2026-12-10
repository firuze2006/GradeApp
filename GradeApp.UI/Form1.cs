
using System;
using System.Windows.Forms;

using GradeApp.Entities;
using GradeApp.DataAccess;
using GradeApp.Business;

namespace GradeApp.UI
{
    public partial class Form1 : Form
    {
        private readonly GradeService service =
            new GradeService(
                new GradeRepository(),
                new StudentRepository(),
                new CourseRepository());

        public Form1()
        {
            InitializeComponent();

            // Düymələrin Click hadisələri
            btnElaveEt.Click += btnElaveEt_Click;
            btnYenile.Click += btnYenile_Click;
            btnSil.Click += btnSil_Click;
            btnOrtaBal.Click += btnOrtaBal_Click;

            // Forma açılarkən işləyəcək
            this.Load += Form1_Load;

            // Rəqəm aralığı
            numQiymet.Minimum = 0;
            numQiymet.Maximum = 100;
        }

        // Forma açılarkən
        private void Form1_Load(object sender, EventArgs e)
        {
            TelebeleriGetir();
            FennleriGetir();
            QiymetleriGetir();
        }

        // Tələbələri ComboBox-a gətirir
        private void TelebeleriGetir()
        {
            cmbTelebe.DataSource = service.GetStudents();

            cmbTelebe.DisplayMember = "FullName";

            cmbTelebe.ValueMember = "StudentId";
        }

        // Fənləri ComboBox-a gətirir
        private void FennleriGetir()
        {
            cmbFenn.DataSource = service.GetCourses();

            cmbFenn.DisplayMember = "CourseName";

            cmbFenn.ValueMember = "CourseId";
        }

        // Bütün qiymətləri DataGridView-da göstərir
        private void QiymetleriGetir()
        {
            dgvQiymetler.DataSource = null;

            dgvQiymetler.DataSource =
                service.GetAllWithDetails();

            // Lazımsız sütunları gizlədirik
            if (dgvQiymetler.Columns["GradeId"] != null)
                dgvQiymetler.Columns["GradeId"].Visible = false;

            if (dgvQiymetler.Columns["StudentId"] != null)
                dgvQiymetler.Columns["StudentId"].Visible = false;

            if (dgvQiymetler.Columns["CourseId"] != null)
                dgvQiymetler.Columns["CourseId"].Visible = false;

            dgvQiymetler.Columns["StudentName"].HeaderText =
                "Tələbə";

            dgvQiymetler.Columns["CourseName"].HeaderText =
                "Fənn";

            dgvQiymetler.Columns["Score"].HeaderText =
                "Qiymət";
        }

        // ComboBox-dan seçilmiş tələbə və fənni götürür
        private Grade QiymetObyektiYarat()
        {
            if (cmbTelebe.SelectedValue == null ||
                cmbFenn.SelectedValue == null)
            {
                throw new Exception("Tələbə və fənn seçin!");
            }

            Grade grade = new Grade();

            grade.StudentId =
                Convert.ToInt32(cmbTelebe.SelectedValue);

            grade.CourseId =
                Convert.ToInt32(cmbFenn.SelectedValue);

            grade.Score = (int)numQiymet.Value;

            return grade;
        }

        // Əlavə et düyməsi
        private void btnElaveEt_Click(object sender, EventArgs e)
        {
            try
            {
                Grade grade = QiymetObyektiYarat();

                service.AddGrade(grade);

                MessageBox.Show(
                    "Qiymət uğurla əlavə edildi!");

                QiymetleriGetir();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Xəbərdarlıq",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Yenilə düyməsi
        private void btnYenile_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvQiymetler.CurrentRow == null)
                {
                    MessageBox.Show("Əvvəlcə qiymət seçin!");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvQiymetler.CurrentRow.Cells["GradeId"].Value);

                Grade grade = QiymetObyektiYarat();

                grade.GradeId = id;

                service.UpdateGrade(grade);

                MessageBox.Show(
                    "Qiymət uğurla yeniləndi!");

                QiymetleriGetir();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Sil düyməsi
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvQiymetler.CurrentRow == null)
                {
                    MessageBox.Show("Əvvəlcə qiymət seçin!");
                    return;
                }

                int id = Convert.ToInt32(
                    dgvQiymetler.CurrentRow.Cells["GradeId"].Value);

                DialogResult result = MessageBox.Show(
                    "Bu qiyməti silmək istəyirsiniz?",
                    "Təsdiq",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    service.DeleteGrade(id);

                    MessageBox.Show(
                        "Qiymət silindi!");

                    QiymetleriGetir();
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Orta bal düyməsi
        private void btnOrtaBal_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTelebe.SelectedValue == null)
                {
                    MessageBox.Show("Tələbə seçin!");
                    return;
                }

                int studentId = Convert.ToInt32(
                    cmbTelebe.SelectedValue);

                decimal? average =
                    service.GetAverageByStudent(studentId);

                if (average == null)
                {
                    lblOrtaBal.Text = "Orta bal: Qiymət yoxdur";
                }
                else
                {
                    lblOrtaBal.Text =
                        "Orta bal: " +
                        average.Value.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbFenn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
