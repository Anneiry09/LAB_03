using Lab03_03;
using System;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class FrmAddStudent : Form
    {
        // Controls
        private Label lblID, lblName, lblFaculty, lblScore;
        private TextBox txtID, txtName;
        private ComboBox cmbFaculty;
        private NumericUpDown nudScore;
        private Button btnAdd, btnCancel;

        // Delegates/events for parent form communication
        public Func<string, bool> CheckDuplicateId;
        public Action<Student> OnAddStudent;

        public FrmAddStudent()
        {
            InitializeComponent();
            InitializeControls();
            BuildUI();
            WireEvents();
        }

        private void InitializeControls()
        {
            lblID = new Label { Text = "Mã số sinh viên", AutoSize = true };
            lblName = new Label { Text = "Họ tên", AutoSize = true };
            lblFaculty = new Label { Text = "Khoa", AutoSize = true };
            lblScore = new Label { Text = "Điểm TB", AutoSize = true };

            txtID = new TextBox();
            txtName = new TextBox();

            cmbFaculty = new ComboBox();

            nudScore = new NumericUpDown();

            btnAdd = new Button { Text = "Thêm" };
            btnCancel = new Button { Text = "Hủy" };
        }

        private void BuildUI()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(16)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

            // Combobox khoa
            cmbFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFaculty.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Ngôn ngữ Anh",
                "Quản trị kinh doanh"
            });
            if (cmbFaculty.Items.Count > 0) cmbFaculty.SelectedIndex = 0;

            // NumericUpDown điểm 0–10
            nudScore.Minimum = 0; nudScore.Maximum = 10; nudScore.DecimalPlaces = 2; nudScore.Increment = 0.25m; nudScore.Value = 7;

            // Bố trí control
            layout.Controls.Add(lblID, 0, 0); layout.Controls.Add(txtID, 1, 0);
            layout.Controls.Add(lblName, 0, 1); layout.Controls.Add(txtName, 1, 1);
            layout.Controls.Add(lblFaculty, 0, 2); layout.Controls.Add(cmbFaculty, 1, 2);
            layout.Controls.Add(lblScore, 0, 3); layout.Controls.Add(nudScore, 1, 3);

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            flow.Controls.Add(btnAdd); flow.Controls.Add(btnCancel);
            layout.Controls.Add(flow, 0, 4); layout.SetColumnSpan(flow, 2);

            Controls.Add(layout);
        }

        private void WireEvents()
        {
            this.AcceptButton = btnAdd;
            this.CancelButton = btnCancel;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            btnAdd.Click += (s, e) => HandleAdd();
        }

        private void HandleAdd()
        {
            string id = txtID.Text?.Trim();
            string name = txtName.Text?.Trim();
            string faculty = cmbFaculty.Text;
            decimal score = nudScore.Value;

            // 1) Bắt buộc
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Mã số, Tên là bắt buộc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Phạm vi điểm 0–10
            if (score < 0 || score > 10)
            {
                MessageBox.Show("Điểm phải nằm trong khoảng 0 - 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3) Trùng MSSV? (kiểm tra dựa trên Form chính)
            if (CheckDuplicateId != null && CheckDuplicateId.Invoke(id))
            {
                MessageBox.Show("Mã số sinh viên bị trùng trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4) Tạo đối tượng & bắn về form cha
            var s = new Student
            {
                StudentID = id,
                FullName = name,
                Faculty = faculty,
                AverageScore = score
            };

            OnAddStudent?.Invoke(s);
            this.DialogResult = DialogResult.OK; // đóng form
        }
    }
}