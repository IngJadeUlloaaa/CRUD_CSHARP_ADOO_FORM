using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using crud.Controllers;
using crud.Models;

namespace crud
{
    public partial class Form1 : Form
    {
        private UserControllers controller = new UserControllers();
        private UserInsertController insertController = new UserInsertController();

        public Form1()
        {
            InitializeComponent();
            LoadUsers();
        }

        public void LoadUsers()
        {
            try
            {
                List<UserModels> users = controller.GetAllUsers();
                dataGridView1.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users:\n" + ex.ToString(), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textNickname_TextChanged(object sender, EventArgs e)
        {

        }

        private void textPasswd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                string nickname = textNickname.Text;
                string passwd = textPasswd.Text;

                if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(passwd))
                {
                    MessageBox.Show("Nickname and Password cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                insertController.InsertUser(nickname, passwd);
                MessageBox.Show("User inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(); // Refresh the user list after insertion
                textNickname.Clear(); // Clear the input fields
                textPasswd.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting user:\n" + ex.ToString(), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
