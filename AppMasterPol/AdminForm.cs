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
    public partial class AdminForm : Form
    {
        bool closing = false;
        AuthorizationPage authorizationPage;
        SqlConnection conn;
        DataTable dataTable;
        private Label cellTooltipLabel;
        private bool exc = false;
        public AdminForm(SqlConnection c, AuthorizationPage ap)
        {
            InitializeComponent();
            this.conn = c;
            button1.Left = (ClientRectangle.Width - button1.Width) / 2;
            this.authorizationPage = ap;
            cellTooltipLabel = new Label();
            cellTooltipLabel.AutoSize = true;
            cellTooltipLabel.BackColor = Color.White;
            cellTooltipLabel.BorderStyle = BorderStyle.FixedSingle;
            cellTooltipLabel.Font = new Font("Segoe UI", 10);
            cellTooltipLabel.Visible = false;
            cellTooltipLabel.Padding = new Padding(4);
            this.Controls.Add(cellTooltipLabel);
            button1.BackColor = ColorTranslator.FromHtml("#67BA80");
        }
        private void LoadTableNames()
        {


            DataTable schema = conn.GetSchema("Tables");

            foreach (DataRow row in schema.Rows)
            {
                string tableName = row[2].ToString();
                comboBox1.Items.Add(tableName);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTable = comboBox1.SelectedItem.ToString();
            LoadTableData(selectedTable);
            decorateDataGridView(dataGridView1);
        }
        private void LoadTableData(string tableName)
        {
            string query = $"SELECT * FROM [{tableName}]";


            using (var adapter = new SqlDataAdapter(query, conn))
            {
                var dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadTableNames();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndex = 0;
            decorateDataGridView(dataGridView1);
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
            dgv.BackgroundColor = ColorTranslator.FromHtml("#F4E8D3"); ;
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

        private void button1_Click(object sender, EventArgs e)
        {

            closing = true;
            this.Close();
            authorizationPage.Show();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            conn.Close();
            if (!closing)
                Application.Exit();
        }
       
    }
}

