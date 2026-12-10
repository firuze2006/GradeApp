using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using GradeApp.Entities;



namespace GradeApp.DataAccess
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
    }
}
