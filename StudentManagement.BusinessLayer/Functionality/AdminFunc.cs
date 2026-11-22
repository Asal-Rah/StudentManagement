using StudentManagement.BusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagement.BusinessLayer.Functionality
{
    public class AdminFunc
    {

        public static bool DefineTerm(CreateTermDto dto)
        {
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            string CheckTermCodeExistence = $"SELECT 1 FROM Term where code = '{dto.TermCode}'";
            string CreateTermquery = $"INSERT INTO Term (code, startdate, enddate, termseason) values ('{dto.TermCode}','{dto.StartDate}','{dto.EndDate}',{dto.Termseason})";
            
            using (SqlConnection con = new SqlConnection(connection))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(CheckTermCodeExistence, con))
                {
                    object? result = cmd.ExecuteScalar();
                    if (result is not null)
                    {
                        return false;
                    }
                }

                using (SqlCommand cmd = new SqlCommand(CreateTermquery, con))
                {

                    try
                    {
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception e)
                    {
                        return false;
                        //throw new Exception("Term could not be created at this moment!!");

                    }
                }
            }
            


        }


        public static bool AddCourseToTerm(TermCourseDto dto)
        {
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            string CheckTermExistence = $"SELECT 1 FROM Term where code = '{dto.TermCode}'";
            string AddCourseTermquery = $"INSERT INTO TermCourses (termcode,courseId) values ('{dto.TermCode}',{dto.CourseId}) ";

            using (SqlConnection con = new SqlConnection(connection))
            {
                con.Open() ;

                using (SqlCommand cmd = new SqlCommand(CheckTermExistence, con))
                {
                    object? result = cmd.ExecuteScalar();
                    if (result is null)
                    {
                        return false;
                    }
                }
                using (SqlCommand cmd = new SqlCommand(AddCourseTermquery, con))
                {

                    try
                    {
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception e)
                    {
                        return false;

                    }
                }
            }
        }
    }
}
