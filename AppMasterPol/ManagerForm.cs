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
    public partial class ManagerForm : Form
    {
        AuthorizationPage authorizationPage;
        SqlConnection conn;
        private Label cellTooltipLabel;
        private bool closing = false;
        List<string> partnersName = new List<string> { };
        List<Partner> partners = new List<Partner> { };
        public ManagerForm(SqlConnection c, AuthorizationPage ap)
        {
            InitializeComponent();
            this.conn = c;
            cellTooltipLabel = new Label();
            cellTooltipLabel.AutoSize = true;
            cellTooltipLabel.BackColor = Color.White;
            cellTooltipLabel.BorderStyle = BorderStyle.FixedSingle;
            cellTooltipLabel.Font = new Font("Segoe UI", 10);
            cellTooltipLabel.Visible = false;
            cellTooltipLabel.Padding = new Padding(4);
            this.Controls.Add(cellTooltipLabel);
            button4.Left = (ClientRectangle.Width - button4.Width) / 2;
            button1.Left = (ClientRectangle.Width - button1.Width) / 2;
            this.authorizationPage = ap;
            button4.BackColor = ColorTranslator.FromHtml("#67BA80");
            button1.BackColor = ColorTranslator.FromHtml("#67BA80");
        }
        private void ManagerForm_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.WrapContents = false; // не переносить на новую строку
            flowLayoutPanel1.AutoScroll = true;
            LoadPartners();
            LoadPartnerHistory();


            decorateDataGridView(dataGridView3);
        }
        private Panel CreatePartnerCard(int id, string type, string name, string director, string phone, int rating, string percent)
        {
            var card = new Panel
            {
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10),
                Margin = new Padding(5),
                Size = new Size(tabControl1.Width - 50, 120), // ширина по контейнеру, высота фиксированная
                BackColor = ColorTranslator.FromHtml("#F4E8D3"),
                AutoSize = false
            };
            card.Tag = (int)id;
            var titleLabel = new Label
            {
                Text = $"{type} | {name}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };
            card.Controls.Add(titleLabel);

            var directorLabel = new Label
            {
                Text = director,
                Font = new Font("Segoe UI", 8),
                AutoSize = true,
                Location = new Point(10, 35)
            };
            card.Controls.Add(directorLabel);

            var phoneLabel = new Label
            {
                Text = phone,
                Font = new Font("Segoe UI", 8),
                AutoSize = true,
                Location = new Point(10, 55)
            };
            card.Controls.Add(phoneLabel);

            var ratingLabel = new Label
            {
                Text = $"Рейтинг: {rating}",
                Font = new Font("Segoe UI", 8),
                AutoSize = true,
                Location = new Point(10, 75)
            };
            card.Controls.Add(ratingLabel);

            var percentLabel = new Label
            {
                Text = $"{percent}%",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(card.ClientSize.Width - 60, 10),
                ForeColor = ColorTranslator.FromHtml("#67BA80") 
            };
            card.Controls.Add(percentLabel);
            card.MouseClick += Card_Click;

            foreach (Control ctrl in card.Controls)
            {
                ctrl.MouseClick += Card_Click;
              
            }

            return card;
        }

        private void Card_Click(object sender, EventArgs e)
        {

            Control c = sender as Control;
            while (c != null)
            {
                if (c.Tag is int partnerId)
                {
                    OpenEditForm(partnerId);
                    return;
                }
                c = c.Parent;
            }

        }
        private void OpenEditForm(int partnerId)
        {
            Partner tmp = partners.FirstOrDefault(p => p.id == partnerId);
            var editForm = new PartnerEditForm(conn, tmp); 
            editForm.ShowDialog();
            LoadPartners();
        }

        private void ManagerForm_FormClosing(object sender, FormClosingEventArgs e)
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
            dgv.BackgroundColor = ColorTranslator.FromHtml("#F4E8D3"); ;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;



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
        private void LoadPartners()
        {


            flowLayoutPanel1.Controls.Clear(); // очистить старые карточки

            string query = "SELECT * FROM partners";

            using (var adapter = new SqlDataAdapter(query, conn))
            {
                var table = new DataTable();
                adapter.Fill(table);

                foreach (DataRow row in table.Rows)
                {
                    int discount = GetDiscount(Convert.ToInt32(row["id"]));
                    Partner tmp = new Partner(Convert.ToInt32(row["id"]), row["name"].ToString(),
                        row["type"].ToString(), Convert.ToInt32(row["rating"]), row["legal_address"].ToString(),
                        row["director_name"].ToString(), row["phone"].ToString(), row["email"].ToString(), discount);
                    partners.Add(tmp);
                    partnersName.Add(row["name"].ToString());

                    var card = CreatePartnerCard(
                        Convert.ToInt32(row["id"]),
                        row["type"].ToString(),
                        row["name"].ToString(),
                        row["director_name"].ToString(),
                        row["phone"].ToString(),
                        Convert.ToInt32(row["rating"]),
                        discount.ToString()
                    );
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            comboBox1.DataSource = partnersName;

        }

        private int GetDiscount(int id)
        {
            string query = $"SELECT quantity FROM partner_orders_items " +
                           "JOIN partner_orders ON order_id = partner_orders.id " +
                           "JOIN partners ON partner_id = partners.id " +
                           $"WHERE partner_id = @id";
            int sum = 0;
            using (var adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                var table = new DataTable();
                adapter.Fill(table);

                foreach (DataRow row in table.Rows)
                {
                    sum += Convert.ToInt32(row["quantity"]);
                }
            }
            if (sum < 10000)
                return 0;
            else if (sum < 50000)
                return 5;
            else if (sum < 300000)
                return 10;
            else
                return 15;

        }

        private void LoadPartnerHistory()
        {
            string query = $"SELECT products.name, quantity, created_at AS date FROM partner_orders_items " +
                            "JOIN partner_orders ON order_id = partner_orders.id "+
                            "JOIN partners ON partner_id = partners.id " +
                            "JOIN products ON product_id = products.id " +
                            $"WHERE partners.name = @name";

            using (var adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@name", comboBox1.SelectedItem);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView3.DataSource = dataTable;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPartnerHistory();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            var editForm = new PartnerEditForm(conn);
            editForm.ShowDialog();
            LoadPartners();
        }
    }
}
