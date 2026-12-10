using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using GradeApp.Entities;

namespace GradeApp.DataAccess
{
    public class StudentRepository : IStudentRepository
    {
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = Db.CreateConnection())
            {
                string query = "SELECT * FROM Students";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student();

                            student.StudentId =
                                (int)reader["StudentId"];

                            student.FirstName =
                                reader["FirstName"].ToString();

                            student.LastName =
                                reader["LastName"].ToString();

                            students.Add(student);
                        }
                    }
                }
            }

            return students;
        }
    }
}
