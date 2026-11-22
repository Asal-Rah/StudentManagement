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
    public partial class Form2 : Form
    {
        private string _username;
        private string _type;
        public Form2(string username, string type)
        {
            _username = username;
            _type = type;
            InitializeComponent();
        }

        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form5 profile = new Form5();
            profile.ShowDialog();
        }

        private void registerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 RegisterForm = new Form3();
            RegisterForm.ShowDialog();
        }

        private void studentListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 studentList = new Form4();
            studentList.ShowDialog();
        }

        private void addANewAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 AdminCreatiion = new Form6();
            AdminCreatiion.ShowDialog();
        }

        private void registerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form7 ProfRegistration = new Form7();
            ProfRegistration.ShowDialog();
        }

        private void professorsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form8 Proflist = new Form8();
            Proflist.ShowDialog();
        }

        private void profileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form9 ProfProfile = new Form9();
            ProfProfile.ShowDialog();
        }

        private void defineNewTermToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Term DefineTerm = new Term();
            DefineTerm.ShowDialog();
        }


        private void addCourseToTermsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TermCourse tc = new TermCourse();
            tc.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangePassword cp = new ChangePassword(_type, _username);
            cp.ShowDialog();
        }

        private void changeUsernameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateUsername uu = new UpdateUsername(type : _type,username: _username);
            uu.ShowDialog();
        }
    }
}
