using StudentManagement.BusinessLayer.Dtos;
using StudentManagement.BusinessLayer.Extensions;
using StudentManagement.BusinessLayer.Functionality;
using StudentManagement.DataLayer;
using System;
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
    public partial class UpdatePersonalInfo : Form
    {
        private int _Id;
        public UpdatePersonalInfo(int Id)
        {
            InitializeComponent();
            _Id = Id;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UpdatePersonalInfoButton_Click(object sender, EventArgs e)
        {

            string nationalCode = StudentFunc.GetNationalCodeById(_Id);
            List<Student> std = StudentFunc.GetStudents(nationalcode: nationalCode);
            
            string newNationalCode = (UpCodetextBox.Text.Length > 0) ? UpCodetextBox.Text : nationalCode;
            string newFirstName = (UpFirstTextbox.Text.Length > 0) ? UpFirstTextbox.Text : std[0].firstName;
            string newLastName = (UpLasttextBox.Text.Length > 0 ) ? UpLasttextBox.Text : std[0].lastName;
            int newAge = (UpAgetextBox.Text.Length > 0) ? Convert.ToInt32(UpAgetextBox.Text) : std[0].age;
            string newPhoneNumber = (UpPhonetextBox.Text.Length > 0) ? UpPhonetextBox.Text.ToMoblieFormat() : std[0].phoneNumber;

            RegisterStudentDto dto = new RegisterStudentDto() 
            { 
                firstName = newFirstName,
                lastName = newLastName,
                age = newAge,
                phoneNumber = newPhoneNumber,
                nationalCode = newNationalCode
            };
            if(UpCodetextBox.Text.Length > 0)
            {
                if(StudentFunc.CheckStudentExistence(dto))
                {
                    MessageBox.Show("A student with this national code already exists!!");
                    return;
                }

                string oldPath = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "images",
                    $"{nationalCode}.jpg"
                ));

                string newPath = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "images",
                    $"{UpCodetextBox.Text}.jpg"
                ));

                if (File.Exists(oldPath))
                {
                    File.Move(oldPath, newPath);
                }
            }
            bool success = StudentFunc.UpdateStudentInfo(dto,_Id);
            if (success)
            {
                MessageBox.Show("The student information was updated successfully!");
            }
            else
            {
                MessageBox.Show("The process was abrupted unexpectedly!!");
            }

            UpCodetextBox.Text = string.Empty;
            UpAgetextBox.Text = string.Empty;
            UpFirstTextbox.Text = string.Empty;
            UpLasttextBox.Text = string.Empty;
            UpPhonetextBox.Text = string.Empty;


        }
    }
}
