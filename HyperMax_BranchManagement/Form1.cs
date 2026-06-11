using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Net;
using System.IO;
using System.Windows.Forms;

namespace HyperMax_BranchManagement
{
    public class LoginForm : Form
    {
        Color hyperBlue = Color.FromArgb(0, 84, 166);
        Color hyperGreen = Color.FromArgb(78, 162, 53);
        Color darkBg = Color.FromArgb(10, 20, 45);
        Color panelBg = Color.FromArgb(18, 35, 75);

        public LoginForm()
        {
            this.Text = "HyperMax — Management Portal";
            this.Size = new Size(440, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.MaximizeBox = false;

            Panel topBar = new Panel { Size = new Size(440, 5), Location = new Point(0, 0), BackColor = hyperBlue };
            this.Controls.Add(topBar);

            PictureBox logo = new PictureBox
            {
                Size = new Size(220, 80),
                Location = new Point(105, 25),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };
            try
            {
                string path = "C:\\Users\\dell\\source\\repos\\HyperMax_BranchManagement\\HyperMax_BranchManagement\\hypermax.png";
                if (File.Exists(path)) logo.Image = Image.FromFile(path);
            }
            catch { }
            this.Controls.Add(logo);

            Label appName = new Label
            {
                Text = "HyperMax",
                ForeColor = Color.FromArgb(0, 140, 220),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(105, 25),
                Size = new Size(220, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };
            if (logo.Image == null) this.Controls.Add(appName);

            Panel banner = new Panel { Size = new Size(340, 38), Location = new Point(48, 118), BackColor = Color.FromArgb(120, 20, 20) };
            this.Controls.Add(banner);
            Label lblRestricted = new Label
            {
                Text = "🔒  RESTRICTED ACCESS — MANAGEMENT ONLY",
                ForeColor = Color.FromArgb(255, 180, 180),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(0, 0),
                Size = new Size(340, 38),
                TextAlign = ContentAlignment.MiddleCenter
            };
            banner.Controls.Add(lblRestricted);

            Label subtitle = new Label
            {
                Text = "Enter your management credentials to continue.",
                ForeColor = Color.FromArgb(120, 150, 200),
                Font = new Font("Segoe UI", 9),
                Location = new Point(48, 168),
                Size = new Size(340, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(subtitle);

            Panel div = new Panel { Size = new Size(340, 1), Location = new Point(48, 196), BackColor = Color.FromArgb(40, 70, 130) };
            this.Controls.Add(div);

            Label lblUser = new Label
            {
                Text = "MANAGER ID / USERNAME",
                ForeColor = Color.FromArgb(100, 140, 200),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(48, 212),
                Size = new Size(340, 18)
            };
            this.Controls.Add(lblUser);

            TextBox txtUser = new TextBox
            {
                Location = new Point(48, 233),
                Size = new Size(340, 34),
                Font = new Font("Segoe UI", 10),
                BackColor = panelBg,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtUser);

            Label lblPass = new Label
            {
                Text = "PASSWORD",
                ForeColor = Color.FromArgb(100, 140, 200),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(48, 282),
                Size = new Size(340, 18)
            };
            this.Controls.Add(lblPass);

            TextBox txtPass = new TextBox
            {
                Location = new Point(48, 300),
                Size = new Size(340, 34),
                Font = new Font("Segoe UI", 10),
                BackColor = panelBg,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };
            this.Controls.Add(txtPass);

            Label lblWarn = new Label
            {
                Text = "⚠  Unauthorized access is strictly prohibited.",
                ForeColor = Color.FromArgb(180, 140, 60),
                Font = new Font("Segoe UI", 8),
                Location = new Point(48, 345),
                Size = new Size(340, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblWarn);

            Label lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(48, 368),
                Size = new Size(340, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblError);

            Button btnLogin = new Button
            {
                Text = "ACCESS MANAGEMENT PORTAL",
                Location = new Point(48, 396),
                Size = new Size(340, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = hyperBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btnLogin);

            Panel bottomAccent = new Panel { Size = new Size(340, 3), Location = new Point(48, 442), BackColor = hyperGreen };
            this.Controls.Add(bottomAccent);

            Label footer = new Label
            {
                Text = "HyperMax by Majid Al Futtaim  •  IT Department",
                ForeColor = Color.FromArgb(60, 90, 140),
                Font = new Font("Segoe UI", 7),
                Location = new Point(48, 500),
                Size = new Size(340, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(footer);

            btnLogin.Click += (s, e) =>
            {
                if (txtUser.Text == "admin" && txtPass.Text == "admin123")
                { this.DialogResult = DialogResult.OK; this.Close(); }
                else
                { lblError.Text = "❌  Invalid credentials. Access denied."; txtPass.Clear(); txtPass.Focus(); }
            };

            txtPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnLogin.PerformClick(); };
            txtUser.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPass.Focus(); };
        }
    }

    public partial class Form1 : Form
    {
        string connectionString = @"Server=localhost\SQLEXPRESS;Database=HyperMax_BranchManagementDB;Trusted_Connection=True;";

        Color hyperBlue = Color.FromArgb(0, 84, 166);
        Color hyperGreen = Color.FromArgb(78, 162, 53);
        Color darkBg = Color.FromArgb(15, 30, 60);
        Color panelBg = Color.FromArgb(22, 45, 90);
        Color rowAlt = Color.FromArgb(235, 243, 255);

        string activeTable = "branch";
        Button activeNavBtn = null;
        Panel mainPanel, crudPanel;
        Label headerTitle;
        TextBox txt1, txt2, txt3, txt4;
        Label lbl1, lbl2, lbl3, lbl4;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        void Form1_Load(object sender, EventArgs e)
        {
            StyleForm();
            LoadData("SELECT * FROM branch", "Branches");
        }

        void StyleForm()
        {
            this.Text = "HyperMax Branch Management System";
            this.BackColor = darkBg;
            this.Size = new Size(1300, 780);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel sidebar = new Panel
            {
                Size = new Size(220, this.ClientSize.Height),
                Location = new Point(0, 0),
                BackColor = panelBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            this.Controls.Add(sidebar);

            // Logo in sidebar
            PictureBox logo = new PictureBox
            {
                Size = new Size(200, 80),
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent 
            };
            try
            {
                string path = @"C:\Users\dell\source\repos\HyperMax_BranchManagement\HyperMax_BranchManagement\hypermax.png";
                if (File.Exists(path)) logo.Image = Image.FromFile(path);
            }
            catch { }
            sidebar.Controls.Add(logo);

            // If no logo file, show text instead
            if (logo.Image == null)
            {
                Label logoText = new Label
                {
                    Text = "HyperMax",
                    ForeColor = Color.FromArgb(0, 140, 220),
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    Location = new Point(10, 20),
                    Size = new Size(200, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                sidebar.Controls.Add(logoText);
            }

            Panel divider = new Panel { Size = new Size(180, 2), Location = new Point(20, 98), BackColor = hyperGreen };
            sidebar.Controls.Add(divider);

            Label menuLabel = new Label
            {
                Text = "NAVIGATION",
                ForeColor = Color.FromArgb(130, 160, 210),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Location = new Point(20, 108),
                Size = new Size(180, 20)
            };
            sidebar.Controls.Add(menuLabel);

            string[] btnNames = { "🏢   Branches", "👤   Employees", "📦   Products", "📊   Inventory" };
            string[] queries = { "SELECT * FROM branch", "SELECT * FROM employee", "SELECT * FROM product", "SELECT * FROM inventory" };
            string[] titles = { "Branches", "Employees", "Products", "Inventory" };
            string[] tables = { "branch", "employee", "product", "inventory" };

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                Button btn = new Button
                {
                    Text = btnNames[i],
                    Size = new Size(200, 48),
                    Location = new Point(10, 134 + i * 56),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = panelBg,
                    ForeColor = Color.FromArgb(200, 220, 255),
                    Font = new Font("Segoe UI", 10),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = hyperBlue;
                btn.Click += (s, ev) =>
                {
                    SetActiveNavBtn(btn);
                    activeTable = tables[idx];
                    LoadData(queries[idx], titles[idx]);
                    ClearInputs();
                };
                sidebar.Controls.Add(btn);
            }

            Button btnLogout = new Button
            {
                Text = "🔒   Logout",
                Size = new Size(200, 40),
                Location = new Point(10, 620),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(180, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Hide();
                    LoginForm login = new LoginForm();
                    if (login.ShowDialog() == DialogResult.OK) this.Show();
                    else Application.Exit();
                }
            };
            sidebar.Controls.Add(btnLogout);

            Label version = new Label
            {
                Text = "v1.0  •  HyperMax Systems",
                ForeColor = Color.FromArgb(80, 110, 160),
                Font = new Font("Segoe UI", 7),
                Location = new Point(10, 665),
                Size = new Size(200, 20)
            };
            sidebar.Controls.Add(version);

            mainPanel = new Panel
            {
                Location = new Point(220, 0),
                Size = new Size(this.ClientSize.Width - 220, this.ClientSize.Height),
                BackColor = Color.FromArgb(240, 245, 255),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(mainPanel);

            Panel headerBar = new Panel
            {
                Size = new Size(mainPanel.Width, 55),
                Location = new Point(0, 0),
                BackColor = hyperBlue,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            mainPanel.Controls.Add(headerBar);

            headerTitle = new Label
            {
                Name = "headerTitle",
                Text = "Branches",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 0),
                Size = new Size(600, 55),
                TextAlign = ContentAlignment.MiddleLeft
            };
            headerBar.Controls.Add(headerTitle);

            crudPanel = new Panel
            {
                Location = new Point(0, 55),
                Size = new Size(mainPanel.Width, 110),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            mainPanel.Controls.Add(crudPanel);
            BuildCrudPanel();

            dataGridView1.Parent = mainPanel;
            dataGridView1.Location = new Point(0, 165);
            dataGridView1.Size = new Size(mainPanel.Width, mainPanel.Height - 165);
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.GridColor = Color.FromArgb(220, 228, 245);
            dataGridView1.RowTemplate.Height = 34;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ColumnHeadersHeight = 42;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = hyperBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridView1.DefaultCellStyle.SelectionBackColor = hyperGreen;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = rowAlt;
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        void BuildCrudPanel()
        {
            crudPanel.Controls.Clear();
            int lx = 10, gap = 170;

            lbl1 = MakeLabel("Field 1", lx, 8); txt1 = MakeTextBox(lx, 8);
            lbl2 = MakeLabel("Field 2", lx + gap, 8); txt2 = MakeTextBox(lx + gap, 8);
            lbl3 = MakeLabel("Field 3", lx + gap * 2, 8); txt3 = MakeTextBox(lx + gap * 2, 8);
            lbl4 = MakeLabel("Field 4", lx + gap * 3, 8); txt4 = MakeTextBox(lx + gap * 3, 8);

            crudPanel.Controls.AddRange(new Control[] { lbl1, txt1, lbl2, txt2, lbl3, txt3, lbl4, txt4 });

            int bx = lx + gap * 4 + 10;
            Button btnAdd = MakeCrudBtn("➕  Add", bx, hyperGreen);
            Button btnUpdate = MakeCrudBtn("✏️  Update", bx + 110, Color.FromArgb(0, 120, 200));
            Button btnDelete = MakeCrudBtn("🗑️  Delete", bx + 220, Color.FromArgb(180, 40, 40));
            Button btnClear = MakeCrudBtn("✖  Clear", bx + 330, Color.FromArgb(100, 100, 120));

            btnAdd.Click += (s, e) => AddRecord();
            btnUpdate.Click += (s, e) => UpdateRecord();
            btnDelete.Click += (s, e) => DeleteRecord();
            btnClear.Click += (s, e) => ClearInputs();

            crudPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });
            SetLabelsForTable(activeTable);
        }

        void SetLabelsForTable(string table)
        {
            switch (table)
            {
                case "branch":
                    lbl1.Text = "Branch Name"; lbl2.Text = "Location"; lbl3.Text = "Phone Number";
                    lbl4.Visible = false; txt4.Visible = false; break;
                case "employee":
                    lbl1.Text = "First Name"; lbl2.Text = "Last Name"; lbl3.Text = "Position";
                    lbl4.Text = "Salary"; lbl4.Visible = true; txt4.Visible = true; break;
                case "product":
                    lbl1.Text = "Product Name"; lbl2.Text = "Category"; lbl3.Text = "Price";
                    lbl4.Visible = false; txt4.Visible = false; break;
                case "inventory":
                    lbl1.Text = "Branch ID"; lbl2.Text = "Product ID"; lbl3.Text = "Quantity";
                    lbl4.Visible = false; txt4.Visible = false; break;
            }
        }

        void AddRecord()
        {
            try
            {
                string sql = "";
                switch (activeTable)
                {
                    case "branch":
                        sql = $"INSERT INTO branch (branch_name,location,phone_number) VALUES ('{txt1.Text}','{txt2.Text}','{txt3.Text}')"; break;
                    case "employee":
                        sql = $"INSERT INTO employee (first_name,last_name,position,salary,branch_id) VALUES ('{txt1.Text}','{txt2.Text}','{txt3.Text}',{txt4.Text},(SELECT TOP 1 branch_id FROM branch))"; break;
                    case "product":
                        sql = $"INSERT INTO product (product_name,category,price) VALUES ('{txt1.Text}','{txt2.Text}',{txt3.Text})"; break;
                    case "inventory":
                        sql = $"INSERT INTO inventory (branch_id,product_id,quantity) VALUES ({txt1.Text},{txt2.Text},{txt3.Text})"; break;
                }
                RunSQL(sql);
                LoadData("SELECT * FROM " + activeTable, headerTitle.Text);
                ClearInputs();
                MessageBox.Show("✅ Record added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void UpdateRecord()
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Select a row to update."); return; }
            try
            {
                var row = dataGridView1.SelectedRows[0];
                string sql = "";
                switch (activeTable)
                {
                    case "branch":
                        sql = $"UPDATE branch SET branch_name='{txt1.Text}',location='{txt2.Text}',phone_number='{txt3.Text}' WHERE branch_id={row.Cells["branch_id"].Value}"; break;
                    case "employee":
                        sql = $"UPDATE employee SET first_name='{txt1.Text}',last_name='{txt2.Text}',position='{txt3.Text}',salary={txt4.Text} WHERE employee_id={row.Cells["employee_id"].Value}"; break;
                    case "product":
                        sql = $"UPDATE product SET product_name='{txt1.Text}',category='{txt2.Text}',price={txt3.Text} WHERE product_id={row.Cells["product_id"].Value}"; break;
                    case "inventory":
                        sql = $"UPDATE inventory SET branch_id={txt1.Text},product_id={txt2.Text},quantity={txt3.Text} WHERE inventory_id={row.Cells["inventory_id"].Value}"; break;
                }
                RunSQL(sql);
                LoadData("SELECT * FROM " + activeTable, headerTitle.Text);
                ClearInputs();
                MessageBox.Show("✅ Record updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void DeleteRecord()
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Select a row to delete."); return; }
            if (MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
            try
            {
                var row = dataGridView1.SelectedRows[0];
                string idCol = activeTable + "_id";
                RunSQL($"DELETE FROM {activeTable} WHERE {idCol}={row.Cells[idCol].Value}");
                LoadData("SELECT * FROM " + activeTable, headerTitle.Text);
                ClearInputs();
                MessageBox.Show("✅ Record deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            switch (activeTable)
            {
                case "branch":
                    txt1.Text = row.Cells["branch_name"].Value?.ToString();
                    txt2.Text = row.Cells["location"].Value?.ToString();
                    txt3.Text = row.Cells["phone_number"].Value?.ToString(); break;
                case "employee":
                    txt1.Text = row.Cells["first_name"].Value?.ToString();
                    txt2.Text = row.Cells["last_name"].Value?.ToString();
                    txt3.Text = row.Cells["position"].Value?.ToString();
                    txt4.Text = row.Cells["salary"].Value?.ToString(); break;
                case "product":
                    txt1.Text = row.Cells["product_name"].Value?.ToString();
                    txt2.Text = row.Cells["category"].Value?.ToString();
                    txt3.Text = row.Cells["price"].Value?.ToString(); break;
                case "inventory":
                    txt1.Text = row.Cells["branch_id"].Value?.ToString();
                    txt2.Text = row.Cells["product_id"].Value?.ToString();
                    txt3.Text = row.Cells["quantity"].Value?.ToString(); break;
            }
        }

        void RunSQL(string sql)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            { con.Open(); new SqlCommand(sql, con).ExecuteNonQuery(); }
        }

        void LoadData(string query, string title)
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(query, new SqlConnection(connectionString));
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                if (headerTitle != null) headerTitle.Text = title;
                SetLabelsForTable(activeTable);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        void ClearInputs() { txt1.Text = txt2.Text = txt3.Text = ""; if (txt4 != null) txt4.Text = ""; }

        void SetActiveNavBtn(Button btn)
        {
            if (activeNavBtn != null)
            { activeNavBtn.BackColor = panelBg; activeNavBtn.ForeColor = Color.FromArgb(200, 220, 255); activeNavBtn.Font = new Font("Segoe UI", 10); }
            btn.BackColor = hyperBlue; btn.ForeColor = Color.White; btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            activeNavBtn = btn;
        }

        Label MakeLabel(string text, int x, int y) => new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(155, 18),
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 80, 120)
        };

        TextBox MakeTextBox(int x, int y) => new TextBox
        {
            Location = new Point(x, y + 20),
            Size = new Size(155, 28),
            Font = new Font("Segoe UI", 9),
            BorderStyle = BorderStyle.FixedSingle
        };

        Button MakeCrudBtn(string text, int x, Color color)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, 30),
                Size = new Size(105, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}