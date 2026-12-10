using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GradeApp.Entities;
using GradeApp.DataAccess;

namespace GradeApp.Business
{
    public class GradeService
    {
        private readonly IGradeRepository gradeRepository;
        private readonly IStudentRepository studentRepository;
        private readonly ICourseRepository courseRepository;

        // Constructor
        public GradeService(
            IGradeRepository gradeRepository,
            IStudentRepository studentRepository,
            ICourseRepository courseRepository)
        {
            this.gradeRepository = gradeRepository;
            this.studentRepository = studentRepository;
            this.courseRepository = courseRepository;
        }

        // Bütün qiymətləri göstərir
        public List<Grade> GetAllWithDetails()
        {
            return gradeRepository.GetAllWithDetails();
        }

        // Tələbələri gətirir
        public List<Student> GetStudents()
        {
            return studentRepository.GetAll();
        }

        // Fənləri gətirir
        public List<Course> GetCourses()
        {
            return courseRepository.GetAll();
        }

        // Qiymət əlavə edir
        public void AddGrade(Grade grade)
        {
            Validate(grade);

            bool exists = gradeRepository.Exists(
                grade.StudentId,
                grade.CourseId,
                null);

            if (exists)
            {
                throw new BusinessException(
                    "Bu tələbənin bu fənn üzrə qiyməti artıq mövcuddur!");
            }

            gradeRepository.Add(grade);
        }

        // Qiyməti yeniləyir
        public void UpdateGrade(Grade grade)
        {
            Validate(grade);

            Grade existingGrade =
                gradeRepository.GetById(grade.GradeId);

            if (existingGrade == null)
            {
                throw new BusinessException(
                    "Qiymət tapılmadı!");
            }

            bool exists = gradeRepository.Exists(
                grade.StudentId,
                grade.CourseId,
                grade.GradeId);

            if (exists)
            {
                throw new BusinessException(
                    "Bu tələbənin bu fənn üzrə başqa qiyməti var!");
            }

            gradeRepository.Update(grade);
        }

        // Qiyməti silir
        public void DeleteGrade(int gradeId)
        {
            Grade grade = gradeRepository.GetById(gradeId);

            if (grade == null)
            {
                throw new BusinessException(
                    "Silinəcək qiymət tapılmadı!");
            }

            gradeRepository.Delete(gradeId);
        }

        // Orta balı hesablayır
        public decimal? GetAverageByStudent(int studentId)
        {
            return gradeRepository.GetAverageByStudent(studentId);
        }

        // Yoxlamalar
        private void Validate(Grade grade)
        {
            if (grade.StudentId <= 0)
            {
                throw new BusinessException(
                    "Tələbə seçilməlidir!");
            }

            if (grade.CourseId <= 0)
            {
                throw new BusinessException(
                    "Fənn seçilməlidir!");
            }

            if (grade.Score < 0 || grade.Score > 100)
            {
                throw new BusinessException(
                    "Qiymət 0-100 arasında olmalıdır!");
            }
        }
    }
}

