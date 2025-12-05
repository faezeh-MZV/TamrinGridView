using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TamrinGridView
{
    public partial class FrmAddPerson : Form
    {

        PersonManagement personManage;
        public Person Person { get; set; }
        public FrmAddPerson()
        {
            InitializeComponent();
            personManage = new PersonManagement();
        }

        private void FrmAddPerson_Load(object sender, EventArgs e)
        {
            if(Person != null)
            {
                txtName.Text = Person.FirstName;
                txtLastName.Text = Person.LastName;
                txtNationalCode.Text = Person.NationalCode;
                if(Person.Gender==Genders.Man)
                {
                    rdiMan.Checked = true;
                }
                else if (Person.Gender == Genders.Woman)
                {
                    rdiWoman.Checked = true;
                }
                else if (Person.Gender == Genders.Unknow)
                {
                    rdiunknow.Checked = true;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool IsEdite = false;
            if(Person == null)
            {
                Person = new Person();
            }
            else
            {
                IsEdite = true;
            }
            Person.FirstName = txtName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = txtNationalCode.Text;
            if(rdiMan.Checked)
            {
                Person.Gender = Genders.Man;
            }
            else if (rdiWoman.Checked)
            {
                Person.Gender = Genders.Woman;
            }
            var isValid = Person.Validate();
            if(!isValid.IsSuccess)
            {
                MessageBox.Show("you are not valid" + isValid.Message);

            }            
            if(!IsEdite)
            {
                personManage.Add(Person);
            }
            DialogResult = DialogResult.OK;


        }
    }
}
