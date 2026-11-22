using StudentManagement.BusinessLayer.Dtos;
using StudentManagement.DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentManagement.BusinessLayer.Functionality
{
    public class ProfessorFunc
    {

        public static bool RegisterProfessor(RegisterProfDto dto)
        {
            bool IsRegistered = false;


            //json
            Professor prof = new Professor(dto.firstName, dto.lastName, dto.age, dto.phoneNumber, dto.nationalCode, dto.card);
            string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "files", "Professors.json");
            string json = JsonSerializer.Serialize(prof);
            File.AppendAllText(path, json + Environment.NewLine);
            //json

            //sql 



            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(connection);
            string query = @"INSERT INTO Professor(firstName, lastName, age, phoneNumber, nationalCode, card)
                            values(@firstName, @lastName, @age, @phoneNumber, @nationalCode, @card)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@firstName", SqlDbType.VarChar, 100).Value = prof.firstName;
            cmd.Parameters.Add("@lastName", SqlDbType.VarChar, 100).Value = prof.lastName;
            cmd.Parameters.Add("@age", SqlDbType.Int).Value = prof.age;
            cmd.Parameters.Add("@phoneNumber", SqlDbType.VarChar, 100).Value = prof.phoneNumber;
            cmd.Parameters.Add("@nationalCode", SqlDbType.VarChar, 100).Value = prof.nationalCode;
            cmd.Parameters.Add("@card", SqlDbType.VarChar, 100).Value = prof.card;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            //sql



            IsRegistered = true;
            return IsRegistered;

        }

        public static bool CheckProfessorExistence(RegisterProfDto dto)
        {
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            string StudentExistencequery = $"SELECT Id from Professor where nationalcode = {dto.nationalCode}";

            using (SqlConnection con = new SqlConnection(connection))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(StudentExistencequery, con))
                {
                    int result = Convert.ToInt32(cmd.ExecuteScalar());
                    if (result != 0)
                    {

                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }



        }



        public static int FindIdByNationalCode(string nationalCode)
        {
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(connection);
            string query = $"SELECT Id FROM Professor where nationalCode = {nationalCode}";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            int Id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return Id;
        }
        public static bool UpdateProfessorInfo(RegisterProfDto dto, int Id)
        {
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            string Updatequery = $"Update Professor set firstName = '{dto.firstName}', lastName = '{dto.lastName}' , nationalCode = '{dto.nationalCode}', phoneNumber = '{dto.phoneNumber}', age = {dto.age}, card = '{dto.card}' where Id = {Id}";
            try
            {
                using (SqlConnection con = new SqlConnection(connection))
                {
                    SqlCommand cmd = new SqlCommand(Updatequery, con);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return true;

                }
            }
            catch (Exception e)
            {
                return false;

            }

        }

        public static List<Professor> GetProfessors(string name = null, string lastname = null, string nationalcode = null)
    {
            List<Professor> proflist = new List<Professor>();
            string query = "SELECT * FROM Professor";
            string connection = "Data Source=.;Initial Catalog=StudentManagement;Integrated Security=True;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(connection))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Professor prof = new Professor(

                         reader["firstName"].ToString(),
                           reader["lastName"].ToString(),
                            (int)reader["age"],
                             reader["phoneNumber"].ToString(),
                            reader["nationalCode"].ToString(),
                            reader["card"].ToString()

                        );

                        if (name == null && lastname == null && nationalcode == null)
                        {
                            proflist.Add(prof);
                            continue;
                        }
                        else if (!string.IsNullOrEmpty(name))
                        {
                            if (prof.firstName != name)
                            {
                                continue;
                            }
                        }
                        else if (!System.String.IsNullOrEmpty(lastname))
                        {
                            if (prof.lastName != lastname)
                            {
                                continue;
                            }
                        }
                        else if (!System.String.IsNullOrEmpty(nationalcode))
                        {
                            if (prof.nationalCode != nationalcode)
                            {
                                continue;
                            }
                        }
                        
                        proflist.Add(prof);





                    }
                }
            }

            return proflist;
    }

    }
}
