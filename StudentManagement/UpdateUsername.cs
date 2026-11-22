using StudentManagement.BusinessLayer.Functionality;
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
    public partial class UpdateUsername : Form
    {
        private int _Id;
        private string _username; 
        private string _type;
        public UpdateUsername( string type, string username = null, int id = 0 )
        {
            InitializeComponent();
            _Id = id;
            _type = type;
            _username = username;
        }

        private void UpdatePersonalInfoButton_Click(object sender, EventArgs e)
        {

            bool success = SharedFunc.ChangeUsername(newUserName: UpUsertextBox.Text, type: _type, Id: _Id, username: _username);
            if(success)
            {
                MessageBox.Show("The username was updated successfully!");
            }
            else
            {
                MessageBox.Show("This username is already taken!!");
            }
        }
    }
}
