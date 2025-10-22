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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using System.Xml.Linq;

namespace AppMasterPol
{
    public partial class SupplierForm : Form
    {
        AuthorizationPage authorizationPage;
        SqlConnection conn;
        int id;
        private Label cellTooltipLabel;
        private bool closing = false;
        public SupplierForm(SqlConnection c, int id, AuthorizationPage ap)
        {
            InitializeComponent();
            this.conn = c;
            this.id = id;
            cellTooltipLabel = new Label();
            cellTooltipLabel.AutoSize = true;
            cellTooltipLabel.BackColor = Color.White;
            cellTooltipLabel.BorderStyle = BorderStyle.FixedSingle;
            cellTooltipLabel.Font = new Font("Segoe UI", 10);
            cellTooltipLabel.Visible = false;
            cellTooltipLabel.Padding = new Padding(4);
            this.Controls.Add(cellTooltipLabel);
            button4.Left = (ClientRectangle.Width - button4.Width) / 2;
            this.authorizationPage = ap;
            button4.BackColor = ColorTranslator.FromHtml("#67BA80");
        }
        private void SupplierForm_Load(object sender, EventArgs e)
        {
            string query = $"SELECT id,name FROM suppliers WHERE user_id = {id}";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {

                try
                {

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            label2.Text = reader["name"].ToString();
                            id = Convert.ToInt32(reader["id"]);
                            label2.ForeColor = ColorTranslator.FromHtml("#67BA80");


                        }
                        else
                        {
                            MessageBox.Show("Данные поставщика не найдены");
                        }
                    }

                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка базы данных: {ex.Message}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
                LoadOrders();
                LoadOrderItems();
            }

            decorateDataGridView(dataGridView1);
            decorateDataGridView(dataGridView3);
        }

        private void SupplierForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!closing)
                Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            closing = true;
            this.Close();
            authorizationPage.Show();
        }
        private void decorateDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.AllowUserToAddRows = true;
            dgv.AllowUserToResizeColumns = true;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = true;

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.BackgroundColor = ColorTranslator.FromHtml("#F4E8D3");
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2; // или EditOnEnter
            dataGridView1.ReadOnly = false;


            // Мягкий цвет выделения
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#67BA80");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Отключаем выделение заголовков
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgv.ColumnHeadersDefaultCellStyle.ForeColor;

            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.GridColor = Color.LightGray;

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.ValueType == typeof(int) || column.ValueType == typeof(DateTime))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }
        private void LoadOrders()
        {


            string query = $"SELECT * FROM material_orders " +
            $"WHERE supplier_id = @id";

            using(var adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable;

                // Получаем id для ComboBox
                var ids = dataTable.AsEnumerable()
                                   .Where(row => !row.IsNull("id"))
                                   .Select(row => row.Field<int>("id"))
                                   .ToList();

                comboBox1.DataSource = ids;
            }


        }

        private void LoadOrderItems()
        {
            string query = $"SELECT * FROM materials_orders_items " +
                $"WHERE order_id = @id";


            using (var adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@id", comboBox1.SelectedItem);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView3.DataSource = dataTable;
            }


        }
  
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrderItems();
        }

    }
}
