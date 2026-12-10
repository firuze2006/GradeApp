using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GradeApp.Entities
{
    public class Grade
    {
        public int GradeId { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public int Score { get; set; }

        public string StudentName { get; set; }

        public string CourseName { get; set; }
    }
}

