using Newtonsoft.Json;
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

namespace StudentManagement
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            listOfStudents();
        }

        int id;
        ArrayList stdtextboxes = new ArrayList();

        public void listOfStudents()
        {
            /*string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "files", "Students.json");
            List<Student> list = new List<Student>();
            if (File.Exists(path))
            {
                foreach (string line in File.ReadLines(path))
                {
                    if (String.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }
                    Student? std = JsonConvert.DeserializeObject<Student>(line);
                    if (std != null)
                    {
                        list.Add(std);
                    }
                    StudentListGrid.AutoGenerateColumns = true;
                    StudentListGrid.DataSource = list;

                }
            }
            else
            {
                throw new Exception("No student could be found!!");

            }*/

            List<Student> students = new List<Student>();
            students = StudentFunc.GetStudents();
            StudentListGrid.AutoGenerateColumns = true;
            StudentListGrid.DataSource = students;

        }

       /* public static List<Student> GetStudents(string name = null, string lastname = null, string nationalcode = null)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "files", "Students.json");
            List<Student> list = new List<Student>();
            if (File.Exists(path))
            {
                foreach (string line in File.ReadLines(path))
                {
                    if (String.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }
                    Student? std = JsonConvert.DeserializeObject<Student>(line);
                    if (std != null)
                    {
                        if (name == null & lastname == null & nationalcode == null)
                        {
                            list.Add(std);
                            continue;
                        }
                        else if (!String.IsNullOrEmpty(name))
                        {
                            if (std.firstName != name)
                            {
                                continue;
                            }
                        }
                        else if (!String.IsNullOrEmpty(lastname))
                        {
                            if (std.lastName != lastname)
                            {
                                continue;
                            }
                        }
                        else if (!String.IsNullOrEmpty(nationalcode))
                        {
                            if (std.nationalCode != nationalcode)
                            {
                                continue;
                            }
                        }
                        list.Add(std);



                    }


                }
                return list;
            }
            else
            {
                throw new Exception("No student could be found!!");

            }

        }*/

        private void FilterButton_Click(object sender, EventArgs e)
        {
            StudentListGrid.DataSource = null;
            string firstName = NameFilter.Text;

            string lastName = LastNameFilter.Text;
            string nationalCode = NationalCodeFilter.Text;
            List<Student> students = new List<Student>();
            students = StudentFunc.GetStudents(firstName, lastName, nationalCode);

            StudentListGrid.AutoGenerateColumns = true;
            StudentListGrid.DataSource = students;


        }

        private void StudentListGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                stdtextboxes.Clear();
                var row = StudentListGrid.Rows[e.RowIndex];
                string nationalCode = row.Cells["nationalCode"].Value.ToString();
                id = StudentFunc.FindIdByNationalCode(nationalCode);
                MessageBox.Show($"The student Id is {id}");
            }

        }
        private void StudentListGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                stdtextboxes.Clear();
                var row = StudentListGrid.Rows[e.RowIndex];
                string nationalCode = row.Cells["nationalCode"].Value.ToString();
                id = StudentFunc.FindIdByNationalCode(nationalCode);

                UpdatePersonalInfo u = new UpdatePersonalInfo(id);
                u.ShowDialog();


                /*stdtextboxes.Add(id);     
                stdtextboxes.Add(row.Cells["age"].Value);
                stdtextboxes.Add(row.Cells["phoneNumber"].Value.ToString());
                stdtextboxes.Add(row.Cells["nationalCode"].Value.ToString());
                stdtextboxes.Add(row.Cells["firstName"].Value.ToString());
                stdtextboxes.Add(row.Cells["lastName"].Value.ToString());*/

                
                        




            }



        }

        //this won't be called cause the button was deleted.
        private void UpdateStdInfoButton_Click(object sender, EventArgs e)
        {
            if (id > 0 && stdtextboxes.Count == 6)
            {
                string nationalCode = (NationalCodeFilter.Text.Length > 0) ? NationalCodeFilter.Text : stdtextboxes[3].ToString();
                string firstName = (NameFilter.Text.Length > 0 ) ? NameFilter.Text : stdtextboxes[4].ToString();
                string lastName =  (LastNameFilter.Text.Length > 0) ? LastNameFilter.Text : stdtextboxes[5].ToString();
                
                string phoneNumber = (string)stdtextboxes[2];
                int age = (int)stdtextboxes[1];
                RegisterStudentDto dto = new RegisterStudentDto()
                {
                    firstName = firstName,
                    lastName = lastName,
                    nationalCode = nationalCode,
                    phoneNumber = phoneNumber,
                    age = age

                };
                if (NationalCodeFilter.Text.Length > 0)
                {
                    if (StudentFunc.CheckStudentExistence(dto))
                    {
                        MessageBox.Show("A student with this national code already exists!!");
                        return;
                    }
                    string oldPath = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "images",
                    $"{stdtextboxes[3].ToString()}.jpg"));

                    string newPath = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "images",
                    $"{NationalCodeFilter.Text}.jpg"));

                    if (File.Exists(oldPath))
                    {
                        File.Move(oldPath, newPath);
                    }
                }

                bool success = StudentFunc.UpdateStudentInfo(dto, id);
                if (success)
                {
                    MessageBox.Show("The Student Information was updated successfully!");
                }
                else
                {
                    MessageBox.Show("The process was abrupted unexpectedly!!");
                }

                NameFilter.Text = string.Empty;
                LastNameFilter.Text = string.Empty;
                NationalCodeFilter.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("You must first click on the row corresponding to the student you want to update");

            }

            
        }
    }
}
