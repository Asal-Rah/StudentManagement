using Microsoft.Data.SqlClient;
using StudentManagement.DataLayer.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace StudentManagement.DataLayer
{
    public class Term
    {
        //public int Id {  get; set; }
        public string code {  get; set; }

        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public TermSeason termSeason { get; set; }

        public Term(string code, DateTime startDate, DateTime endDate, TermSeason termSeason)
        {
            if (String.IsNullOrEmpty(code))
            {
                throw new Exception("Term code must be specified!!");

            }

            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(connection);

            
            string CheckTermDate = $"SELECT 1 From Term where (startDate between '{startDate}' and '{endDate}') OR (enddate between '{startDate}' and '{endDate}')";
            using (SqlCommand cmd = new SqlCommand(CheckTermDate,con))
            {
                con.Open();
                object? result = cmd.ExecuteScalar();
                if(result is not null)
                {
                    throw new Exception("The time period of this term interferes with previously-defined terms!!");

                }
                
            }





        }

        

        
        

    }
}
