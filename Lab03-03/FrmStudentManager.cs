using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class FrmStudentManager : Form
    {
        // MENU
        private readonly MenuStrip menu = new MenuStrip();
        private readonly ToolStripMenuItem mnuFunc = new ToolStripMenuItem("Chức năng");
        private readonly ToolStripMenuItem mnuNew = new ToolStripMenuItem("Thêm mới");
        private readonly ToolStripMenuItem mnuExit = new ToolStripMenuItem("Thoát");

        // TOOLSTRIP
        private readonly ToolStrip tool = new ToolStrip();
        private readonly ToolStripButton btnNew = new ToolStripButton("Thêm mới");
        private readonly ToolStripLabel lblSearch = new ToolStripLabel("Tìm tên:");
        private readonly ToolStripTextBox txtSearch = new ToolStripTextBox();

        // GRID
        private readonly DataGridView dgv = new DataGridView();

        // STATUS
        private readonly StatusStrip status = new StatusStrip();
        private readonly ToolStripStatusLabel sbCount = new ToolStripStatusLabel();

        // DATA (đổ thủ công, không dùng DataSource)
        private readonly List<Student> _students = new List<Student>();

        public FrmStudentManager()
        {
            Text = "Lab03-03 – Quản lý Sinh viên";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 900; Height = 560;

            BuildUI();
            WireEvents();
            LoadSeed();
            RefreshGrid();
        }

        private void BuildUI()
        {
            SuspendLayout();

            // ===== Menu =====
            mnuNew.ShortcutKeys = Keys.Control | Keys.N;
            mnuFunc.DropDownItems.AddRange(new ToolStripItem[] { mnuNew, mnuExit });
            menu.Items.Add(mnuFunc);
            menu.Dock = DockStyle.Top;

            // ===== ToolStrip =====
            txtSearch.AutoSize = false; txtSearch.Width = 240;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            tool.Items.AddRange(new ToolStripItem[] { btnNew, new ToolStripSeparator(), lblSearch, txtSearch });
            tool.Dock = DockStyle.Top;

            // ===== DataGridView =====
            dgv.Dock = DockStyle.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AutoGenerateColumns = false;
            dgv.ColumnHeadersVisible = true;           // đảm bảo hiện header
            dgv.EnableHeadersVisualStyles = true;      // style header mặc định

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStudentID", HeaderText = "MSSV" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFullName", HeaderText = "Họ tên" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFaculty", HeaderText = "Khoa" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAverage", HeaderText = "Điểm TB" });

            // ===== StatusStrip =====
            status.Items.Add(sbCount);
            status.Dock = DockStyle.Bottom;

            // *** THỨ TỰ THÊM CONTROL (rất quan trọng) ***
            // Dock xử lý theo thứ tự thêm: control thêm SAU sẽ “chiếm mép” trước.
            // Muốn Menu trên cùng, ToolStrip dưới Menu, DGV lấp phần còn lại:
            Controls.Add(dgv);      // Fill
            Controls.Add(tool);     // Top (dưới Menu)
            Controls.Add(menu);     // Top (trên cùng)
            Controls.Add(status);   // Bottom

            // Không gọi BringToFront cho menu/tool nữa
            MainMenuStrip = menu;

            ResumeLayout(true);
        }


        private void WireEvents()
        {
            mnuNew.Click += (s, e) => OpenAddForm();
            mnuExit.Click += (s, e) => Close();
            btnNew.Click += (s, e) => OpenAddForm();
            txtSearch.TextChanged += (s, e) => ApplyFilter(txtSearch.Text);
        }

        private void LoadSeed()
        {
            _students.AddRange(new[]
            {
                new Student{ StudentID = "2211000001", FullName = "Nguyễn Văn A", Faculty = "Công nghệ thông tin", AverageScore = 8.2m },
                new Student{ StudentID = "2211000002", FullName = "Trần Thị B",    Faculty = "Ngôn ngữ Anh",       AverageScore = 7.1m },
                new Student{ StudentID = "2211000003", FullName = "Lê Văn C",      Faculty = "Quản trị kinh doanh",AverageScore = 6.5m },
            });
        }

        private void OpenAddForm()
        {
            using (var f = new FrmAddStudent())
            {
                // Kiểm tra trùng MSSV (dựa danh sách hiện có)
                f.CheckDuplicateId = id => _students.Any(x =>
                    string.Equals(x.StudentID?.Trim(), id?.Trim(), StringComparison.OrdinalIgnoreCase));

                // Nhận dữ liệu từ form con
                f.OnAddStudent += s =>
                {
                    _students.Add(s);
                    RefreshGrid();
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                f.ShowDialog(this);
            }
        }

        private void RefreshGrid(List<Student> view = null)
        {
            var data = view ?? _students;
            dgv.Rows.Clear();
            foreach (var s in data)
            {
                int i = dgv.Rows.Add();
                dgv.Rows[i].Cells["colStudentID"].Value = s.StudentID;
                dgv.Rows[i].Cells["colFullName"].Value = s.FullName;
                dgv.Rows[i].Cells["colFaculty"].Value = s.Faculty;
                dgv.Rows[i].Cells["colAverage"].Value = s.AverageScore.ToString("0.##");
            }
            sbCount.Text = $"Tổng: {data.Count} sinh viên";
        }

        private void ApplyFilter(string keyword)
        {
            keyword = (keyword ?? string.Empty).Trim();
            if (keyword.Length == 0) { RefreshGrid(); return; }

            var view = _students
                .Where(s => !string.IsNullOrEmpty(s.FullName) &&
                            s.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            RefreshGrid(view);
        }
    }
}
