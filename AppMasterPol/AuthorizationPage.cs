using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppMasterPol
{
    enum Role
    {
        admin,
        manager,
        supplier,
        partner
    }
    public partial class AuthorizationPage : Form
    {
        string connectionString = "Server=MSI;Database=MasterPolBD;Trusted_Connection=True;MultipleActiveResultSets=True;";
        private Role role;
        SqlConnection conn;
        public AuthorizationPage()
        {
            InitializeComponent();
            comboBox1.DataSource = Enum.GetNames(typeof(Role));
            pictureBox1.Left = (ClientRectangle.Width - pictureBox1.Width) / 2;
            label2.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            label3.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            label4.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            textBox1.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            textBox2.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            comboBox1.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            button1.Left = (ClientRectangle.Width - textBox1.Width) / 2;
            button1.BackColor = ColorTranslator.FromHtml("#67BA80");
        }
        private void button1_Click(object sender, EventArgs e)
        {

            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            role = (Role)Enum.Parse(typeof(Role), comboBox1.SelectedItem.ToString());

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }
            conn = new SqlConnection(connectionString);
            conn.Open();
            string table = "users";
            string table2 = "roles";
            string id_name = table + ".id";
            string query = $"SELECT {id_name} FROM {table} JOIN {table2} ON {table}.role_id = {table2}.id  WHERE login = @login AND password = @pass AND name = @role";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@pass", password);
                cmd.Parameters.AddWithValue("@role", comboBox1.SelectedItem.ToString());
                try
                {

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        int id = Convert.ToInt32(result);

                        switch (role) {
                            case (Role.admin):
                                AdminForm adminForm = new AdminForm(conn, this);
                                adminForm.Show();
                                this.Hide();
                                break;
                            case (Role.partner):
                                PartnersForm partnersForm = new PartnersForm(conn, id, this);
                                partnersForm.Show();
                                this.Hide();
                                break;
                            case (Role.supplier):
                                SupplierForm supplierForm = new SupplierForm(conn,id, this);
                                supplierForm.Show();
                                this.Hide();
                                break;
                            case (Role.manager):
                                ManagerForm managerForm = new ManagerForm(conn, this);
                                managerForm.Show();
                                this.Hide();
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
