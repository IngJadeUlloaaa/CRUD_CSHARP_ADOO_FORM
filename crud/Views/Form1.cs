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
        private UserUpdateController updateController = new UserUpdateController();
        private UserDeleteController deleteController = new UserDeleteController();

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
                // Verificar si ya se agregó la columna para evitar duplicados
                if (!dataGridView1.Columns.Contains("btnEditar") || !dataGridView1.Columns.Contains("btnDelete"))
                {
                    DataGridViewButtonColumn editButton = new DataGridViewButtonColumn();
                    editButton.HeaderText = "Acciones";
                    editButton.Text = "Editar";
                    editButton.Name = "btnEditar";
                    editButton.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(editButton);

                    DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn();
                    deleteButton.HeaderText = "Acciones";
                    deleteButton.Text = "Borrar";
                    deleteButton.Name = "btnDelete";
                    deleteButton.UseColumnTextForButtonValue = true;
                    dataGridView1.Columns.Add(deleteButton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users:\n" + ex.ToString(), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar que se hizo clic en una celda de botón
            if (e.ColumnIndex == dataGridView1.Columns["btnEditar"].Index && e.RowIndex >= 0 || e.ColumnIndex == dataGridView1.Columns["btnDelete"].Index && e.RowIndex >= 0)
            {
                // Obtener la fila seleccionada
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Obtener datos
                textId.Text = row.Cells["Id"].Value.ToString();
                textNickname.Text = row.Cells["Nickname"].Value.ToString();
                textPasswd.Text = "*****";
            }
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string nickname = textNickname.Text;
            string passwd = textPasswd.Text;
            int id = Convert.ToInt32(textId.Text);

            if (string.IsNullOrWhiteSpace(nickname) || string.IsNullOrWhiteSpace(passwd))
            {
                MessageBox.Show("Nickname y contraseña no pueden estar vacíos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                updateController.UpdateUser(id, nickname, passwd);
                MessageBox.Show("Usuario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
                textId.Clear();
                textNickname.Clear();
                textPasswd.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar:\n" + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textId.Text);

            if (id <= 0)
            {
                MessageBox.Show("Please select a valid user to delete.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            deleteController.DeleteUser(id);
            MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers(); // Refresh the user list after deletion
            textId.Clear(); // Clear the input fields
            textNickname.Clear();
            textPasswd.Clear();
        }
    }
}
