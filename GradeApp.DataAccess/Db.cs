using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using GradeApp.Entities;

namespace GradeApp.DataAccess
{
    public static class Db
    {
        public static SqlConnection CreateConnection()
        {
            var cs = ConfigurationManager
                .ConnectionStrings["GradeDB"];

            if (cs == null)
            {
                throw new InvalidOperationException(
                    "GradeDB bağlantısı tapılmadı");
            }

            return new SqlConnection(cs.ConnectionString);
        }
    }
}

