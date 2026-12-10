using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GradeApp.Entities;
using System.Data.SqlClient;

namespace GradeApp.DataAccess
{
    public class CourseRepository : ICourseRepository
    {
        public List<Course> GetAll()
        {
            List<Course> courses = new List<Course>();

            using (SqlConnection con = Db.CreateConnection())
            {
                string query = "SELECT * FROM Courses";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Course course = new Course();

                            course.CourseId =
                                (int)reader["CourseId"];

                            course.CourseName =
                                reader["CourseName"].ToString();

                            courses.Add(course);
                        }
                    }
                }
            }

            return courses;
        }
    }
}
