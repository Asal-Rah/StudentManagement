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
    public partial class UpdateProfInfo : Form
    {
        private string _nationalcode;
        public UpdateProfInfo(string nationalcode)
        {
            InitializeComponent();
            _nationalcode = nationalcode;
        }

        private void UpdateProfInfoButton_Click(object sender, EventArgs e)
        {

            int id = ProfessorFunc.FindIdByNationalCode(_nationalcode);
            List<Professor> prof = ProfessorFunc.GetProfessors(nationalcode :_nationalcode);

            string newNationalCode = (ProfUpCodetextBox.Text.Length > 0) ? ProfUpCodetextBox.Text : _nationalcode;
            string newFirstName = (ProfUpFirstTextbox.Text.Length > 0) ? ProfUpFirstTextbox.Text : prof[0].firstName;
            string newLastName = (ProfUpLasttextBox.Text.Length > 0) ? ProfUpLasttextBox.Text : prof[0].lastName;
            int newAge = (ProfUpAgetextBox.Text.Length > 0) ? Convert.ToInt32(ProfUpAgetextBox.Text) : prof[0].age;
            string newPhoneNumber = (ProfUpPhonetextBox.Text.Length > 0) ? ProfUpPhonetextBox.Text.ToMoblieFormat() : prof[0].phoneNumber;
            string newCard = (ProfUpCardtextBox.Text.Length > 0) ? ProfUpCardtextBox.Text : prof[0].card ;
            RegisterProfDto dto = new RegisterProfDto()
            {
                firstName = newFirstName,
                lastName = newLastName,
                age = newAge,
                phoneNumber = newPhoneNumber,
                nationalCode = newNationalCode,
                card = newCard
            };
            if (ProfUpCodetextBox.Text.Length > 0)
            {
                if (ProfessorFunc.CheckProfessorExistence(dto))
                {
                    MessageBox.Show("A Professor with this national code already exists!!");
                    return;
                }
                string oldPath = Path.GetFullPath(Path.Combine(
                AppContext.BaseDirectory, "..", "..", "..", "images",
                $"{_nationalcode}.jpg"
                 ));

                string newPath = Path.GetFullPath(Path.Combine(
                    AppContext.BaseDirectory, "..", "..", "..", "images",
                    $"{ProfUpCodetextBox.Text}.jpg"
                ));

                if (File.Exists(oldPath))
                {
                    File.Move(oldPath, newPath);
                }
            }

            bool success = ProfessorFunc.UpdateProfessorInfo(dto, id);
            if(success)
            {
                MessageBox.Show("The professor info was updated successfully!");
            }
            else
            {
                MessageBox.Show("Somethig went wrong!!");
            }


        }
    }
}
