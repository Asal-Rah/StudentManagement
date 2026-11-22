using Microsoft.Data.SqlClient;
using StudentManagement.BusinessLayer.Dtos;
using StudentManagement.BusinessLayer.Functionality;
using StudentManagement.DataLayer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentManagement
{
    public partial class CoursesList : Form
    {
        private int _Id;

        public CoursesList(int Id )
        {
            _Id = Id;
            InitializeComponent();
            ArrayList output  = GetCourses();
            List<Course> list = (List<Course>)output[0];
            List<string> termcodes = (List<string>)output[1];
            

            CourseListGrid.AutoGenerateColumns = true;
            CourseListGrid.DataSource = list;

            /*var termColumn = new DataGridViewTextBoxColumn
            {
                Name = "TermCode",
                HeaderText = "Term Code",
                DataPropertyName = "",
                ReadOnly = true
            };

            var newlist = termcodes
            .Select(code => new { TermCode = code })
            .ToList();

            CourseListGrid.Columns.Add(termColumn);

            for (int i = 0; i < newlist.Count; i++)
            {
                CourseListGrid.Rows[i].Cells["TermCode"].Value = newlist[i];
            }*/

            termcodelistofcourse.AutoGenerateColumns = true;
            termcodelistofcourse.DataSource = termcodes
            .Select(code => new { TermCode = code })
            .ToList();




        }


        public ArrayList GetCourses()
        {
            ArrayList output = new ArrayList();
            List<string> termcodes = new List<string>();
            List<Course> list = new List<Course>();
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(connection);
            string query = @"SELECT c.* , (select top 1 termcode from TermCourses where CourseId = c.Id) as term FROM Course c 
                            where id in (select tc.courseid from TermCourses tc join 
                                         Term t on t.code = tc.termcode 
                                          where t.startdate > @today )";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@today", SqlDbType.DateTime).Value = DateTime.Now;
            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

           
                while (reader.Read())
                {

                    SqlConnection conProf = new SqlConnection(connection);
                    string GetProf = @"SELECT firstName + ' ' + lastName from Professor where Id = @ProfessorId";
                    SqlCommand GetProfCmd = new SqlCommand(GetProf, conProf);
                    GetProfCmd.Parameters.Add("@ProfessorId", SqlDbType.Int).Value = reader.GetInt32(reader.GetOrdinal("ProfessorId"));

                    conProf.Open();

                    SqlDataReader Prof = GetProfCmd.ExecuteReader();
                    string ProfessorName = default;

                    if (Prof.Read())
                    {
                        ProfessorName = Prof.GetString(0);
                    }


                    Course course = new Course
                    {

                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        courseName = reader.GetString(reader.GetOrdinal("courseName")),
                        description = reader.GetString(reader.GetOrdinal("CourseDescription")),
                        professor = ProfessorName,
                        price = reader.GetDecimal(reader.GetOrdinal("price"))
                    };
                    list.Add(course);
                    termcodes.Add(reader.GetString(reader.GetOrdinal("Term")));


                




            }
                
            if (list.Count > 0 )
                   output.Add(list);
                   output.Add(termcodes);
                   return output;
            
            
             throw new Exception("No courses are available!!");
            


        }

        private void EnrollButton_Click(object sender, EventArgs e)
        {
           
            int ChosenCourseId = int.Parse(CourseTextBox.Text);
            // string nationalCode = nationalCodeCourseTextBox.Text;

            EnrollmentDto dto = new EnrollmentDto
            {
                ChosenCourseId = ChosenCourseId,
                StudentId = _Id
            }; 

            bool success = StudentFunc.enroll(dto);
            if (success)
            {
                MessageBox.Show("Enrollment registered successfully.");
            }
            else
            {
                MessageBox.Show("The enrollment process was not finished successfully!!");
            }










            



        }
    }
}
