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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AppMasterPol
{
    public partial class PartnerEditForm : Form

    {
        SqlConnection conn;
        Partner partner;
        private Label cellTooltipLabel;
        private bool closing = false;
        private bool isExist = false;
        public PartnerEditForm(SqlConnection c, Partner partner)
        {
            InitializeComponent();
            this.conn = c;
            button4.BackColor = ColorTranslator.FromHtml("#67BA80");
            this.partner = partner;
            isExist = true;
            textBox1.Text = partner.name;
            textBox2.Text = partner.legal_address.ToString();
            numericUpDown1.Value = partner.rating;
            textBox4.Text = partner.director_name.ToString();
            textBox5.Text = partner.phone;
            textBox6.Text = partner.email;
            label9.Text = partner.discount.ToString() + "%";
            int index = comboBox1.Items.IndexOf(partner.type);
            if (index != -1)
            {
                comboBox1.SelectedIndex = index;
            }
        }
        public PartnerEditForm(SqlConnection c)
        {
            InitializeComponent();
            this.conn = c;
            button4.BackColor = ColorTranslator.FromHtml("#67BA80");
        }
        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                errorMessage = "Поле 'Name' обязательно для заполнения.";
                textBox1.Focus();
                return false;
            }
            if (comboBox1.SelectedIndex == -1)
            {
                errorMessage = "Выберите тип партнёра.";
                comboBox1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                errorMessage = "Адрес обязателен.";
                textBox2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                errorMessage = "Укажите ФИО директора.";
                textBox4.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                errorMessage = "Телефон обязателен.";
                textBox5.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBox6.Text))
            {
                errorMessage = "Некорректный формат email.";
                textBox6.Focus();
                return false;

            }

            return true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error))
            {
                MessageBox.Show(error, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(!isExist)
                partner = new Partner();
            partner.name = textBox1.Text.Trim();
            partner.type = comboBox1.SelectedItem.ToString();
            partner.rating = (int)numericUpDown1.Value;
            partner.legal_address = textBox2.Text.Trim();
            partner.director_name = textBox4.Text.Trim();
            partner.phone = textBox5.Text.Trim();
            partner.email = textBox6.Text.Trim();

            try
            {
                if (isExist)
                {
                    UpdatePartnerInDatabase(partner);
                }
                else
                {
                    InsertPartnerIntoDatabase(partner);
                }

                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; 
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdatePartnerInDatabase(Partner p)
        {
            string query = @"
                UPDATE partners 
                SET name = @name, type = @type, rating = @rating, 
                    legal_address = @address, director_name = @director, 
                    phone = @phone, email = @email
                WHERE id = @id";

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", p.name);
                cmd.Parameters.AddWithValue("@type", p.type);
                cmd.Parameters.AddWithValue("@rating", p.rating);
                cmd.Parameters.AddWithValue("@address", p.legal_address);
                cmd.Parameters.AddWithValue("@director", p.director_name);
                cmd.Parameters.AddWithValue("@phone", p.phone);
                cmd.Parameters.AddWithValue("@email", p.email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@id", p.id);

                cmd.ExecuteNonQuery();
            }
        }

        private void InsertPartnerIntoDatabase(Partner p)
        {
            string query = @"
        INSERT INTO partners (user_id, type, name, legal_address, INN, director_name, phone, email, rating, discount, logo_path)
        VALUES (NULL, @type, @name, @address, NULL, @director, @phone, @email, @rating, NULL, NULL)";

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", p.name);
                cmd.Parameters.AddWithValue("@type", p.type);
                cmd.Parameters.AddWithValue("@rating", p.rating);
                cmd.Parameters.AddWithValue("@address", p.legal_address);
                cmd.Parameters.AddWithValue("@director", p.director_name);
                cmd.Parameters.AddWithValue("@phone", p.phone);
                cmd.Parameters.AddWithValue("@email", p.email);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Партнёр успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
                else
                {
                    MessageBox.Show("Не удалось добавить запись.");
                }
            }
        }
    }
}
