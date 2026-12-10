using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GradeApp.Entities;
using System.Data.SqlClient;

namespace GradeApp.DataAccess
{
    public class GradeRepository : IGradeRepository
    {
        // Bütün qiymətləri tələbə və fənn adları ilə gətirir
        public List<Grade> GetAllWithDetails()
        {
            List<Grade> grades = new List<Grade>();

            string query = @"
                SELECT
                    g.GradeId,
                    g.StudentId,
                    g.CourseId,
                    g.Score,
                    s.FirstName + ' ' + s.LastName AS StudentName,
                    c.CourseName
                FROM Grades g
                INNER JOIN Students s
                    ON g.StudentId = s.StudentId
                INNER JOIN Courses c
                    ON g.CourseId = c.CourseId";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Grade grade = new Grade();

                        grade.GradeId = (int)reader["GradeId"];
                        grade.StudentId = (int)reader["StudentId"];
                        grade.CourseId = (int)reader["CourseId"];
                        grade.Score = (int)reader["Score"];

                        grade.StudentName =
                            reader["StudentName"].ToString();

                        grade.CourseName =
                            reader["CourseName"].ToString();

                        grades.Add(grade);
                    }
                }
            }

            return grades;
        }

        // Tələbənin orta balını hesablayır
        public decimal? GetAverageByStudent(int studentId)
        {
            string query = @"
                SELECT AVG(Score * 1.0)
                FROM Grades
                WHERE StudentId = @id";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", studentId);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value)
                    return null;

                return Convert.ToDecimal(result);
            }
        }

        // Eyni tələbə və fənn üzrə qiymət varmı?
        public bool Exists(int studentId, int courseId, int? gradeId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Grades
                WHERE StudentId = @studentId
                AND CourseId = @courseId
                AND (@gradeId IS NULL OR GradeId <> @gradeId)";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@studentId", studentId);
                cmd.Parameters.AddWithValue("@courseId", courseId);

                cmd.Parameters.AddWithValue(
                    "@gradeId",
                    (object)gradeId ?? DBNull.Value);

                con.Open();

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        // Yeni qiymət əlavə edir
        public void Add(Grade grade)
        {
            string query = @"
                INSERT INTO Grades (StudentId, CourseId, Score)
                VALUES (@studentId, @courseId, @score)";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@studentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@courseId", grade.CourseId);
                cmd.Parameters.AddWithValue("@score", grade.Score);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // Mövcud qiyməti yeniləyir
        public void Update(Grade grade)
        {
            string query = @"
                UPDATE Grades
                SET StudentId = @studentId,
                    CourseId = @courseId,
                    Score = @score
                WHERE GradeId = @gradeId";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@studentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@courseId", grade.CourseId);
                cmd.Parameters.AddWithValue("@score", grade.Score);
                cmd.Parameters.AddWithValue("@gradeId", grade.GradeId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // Qiyməti silir
        public void Delete(int gradeId)
        {
            string query = @"
                DELETE FROM Grades
                WHERE GradeId = @id";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", gradeId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        // ID-yə görə qiyməti tapır
        public Grade GetById(int gradeId)
        {
            string query = @"
                SELECT GradeId, StudentId, CourseId, Score
                FROM Grades
                WHERE GradeId = @id";

            using (SqlConnection con = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", gradeId);

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Grade grade = new Grade();

                        grade.GradeId = (int)reader["GradeId"];
                        grade.StudentId = (int)reader["StudentId"];
                        grade.CourseId = (int)reader["CourseId"];
                        grade.Score = (int)reader["Score"];

                        return grade;
                    }
                }
            }

            return null;
        }
    }
}
