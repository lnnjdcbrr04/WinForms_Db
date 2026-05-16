using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinForms_Db;

namespace WinForms_Db
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void RefreshData()
        {
            UserController userCon = new UserController();
            dataGridView1.DataSource = userCon.LoadData();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UserController userCon = new UserController();
            dataGridView1.DataSource = userCon.LoadData(); 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtUsername.Text;
            string pass = txtPw.Text;

            UserController userCon = new UserController();
            userCon.AddUser (name, pass);
            RefreshData();
        }
    }
}
