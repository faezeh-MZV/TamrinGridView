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
    public partial class FrmPersons : Form
    {
        PersonManagement personManage = new PersonManagement();
        public FrmPersons()
        {
            InitializeComponent();
        }
        private void ApdateDgv()
        {
            dgvPersons.DataSource = personManage.InserPerson().ToList();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmAddPerson addperson = new FrmAddPerson();
            if(addperson.ShowDialog()==DialogResult.OK)
            {
                ApdateDgv();
            }
        }

        private void FrmPersons_Load(object sender, EventArgs e)
        {
            ApdateDgv();
        }

        private void dgvPersons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex<0)
            {
                return;
            }
            if(e.ColumnIndex==dgvPersons.Columns[ColeDelete.Name].Index)
            {
                var result = AlertHelper.Question("Are You Sure Delete?");
                if(result==DialogResult.No)
                {
                    return;
                }
                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                if(person!=null)
                {
                    personManage.RemovePerson(person);
                    ApdateDgv();
                }
            }
            else if (e.ColumnIndex == dgvPersons.Columns[ColeEdite.Name].Index)
            {                              
                var person = dgvPersons.Rows[e.RowIndex].DataBoundItem as Person;
                var addPerson = new FrmAddPerson()
                {
                    Person = person
                };
                if(addPerson.ShowDialog()==DialogResult.OK)
                {
                    ApdateDgv();
                }
            }
        }
    }
}
