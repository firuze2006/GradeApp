using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using GradeApp.Entities;


namespace GradeApp.DataAccess
{
    public interface IGradeRepository
    {
        List<Grade> GetAllWithDetails();

        decimal? GetAverageByStudent(int studentId);

        bool Exists(int studentId, int courseId, int? gradeId);

        void Add(Grade grade);

        void Update(Grade grade);

        void Delete(int gradeId);

        Grade GetById(int gradeId);
    }
}
