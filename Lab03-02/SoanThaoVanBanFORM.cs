using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class SoanThaoVanBanFORM : Form
    {
        public SoanThaoVanBanFORM()
        {
            InitializeComponent();
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.ShowColor = true;
            fontDialog.ShowApply = true;
            fontDialog.ShowEffects = true;
            fontDialog.ShowHelp = true;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog.Font;
                richTextBox1.ForeColor = fontDialog.Color;
            }

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            //chứa tất cả các font có trong hệ thống 

            toolStripComboBox1.SelectedItem = "Tahoma";
            foreach (FontFamily font in FontFamily.Families)
            {
                toolStripComboBox1.Items.Add(font.Name.ToString());
            }
            toolStripComboBox1.SelectedItem = "Tahoma";
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {
            //chứa tất cả các cỡ chữ từ 8 đến 72
            toolStripComboBox2.SelectedItem = "14";
            for (int i = 8; i <= 72; i++)
            {
                toolStripComboBox2.Items.Add(i.ToString());
            }

            toolStripComboBox2.SelectedIndex = 14;
        }

        private void SoanThaoVanBanFORM_Load(object sender, EventArgs e)
        {
            //khi load form thì gọi 2 sự kiện click của 2 combobox để load dữ liệu
            toolStripComboBox1_Click(sender, e);
            toolStripComboBox2_Click(sender, e);
            //mặc định font là Arial, cỡ chữ là 14
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = "14";

        }

        private void toolStripTaoVanBan_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = "14";
            // 

        }

        private void tạoVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = "14";
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Filter = "Text Files|*.txt|RichText files (*.rtf)|*.rtf";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = openFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        richTextBox1.LoadFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        richTextBox1.LoadFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //lưu nội dung văn bản thông qua SaveFileDialog\
            //nếu là văn bản mới thì lưu với tên mới còn nếu là văn bản đã mở thì lưu đè lên file đó và thông báo
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.Filter = "Text Files|*.txt|RichText files (*.rtf)|*.rtf";
            saveFileDialog.RestoreDirectory = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = saveFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        richTextBox1.SaveFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        richTextBox1.SaveFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }
                    MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.Filter = "Text Files|*.txt|RichText files (*.rtf)|*.rtf";
            saveFileDialog.RestoreDirectory = true;
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = saveFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        richTextBox1.SaveFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        richTextBox1.SaveFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }
                    MessageBox.Show("Lưu file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInDam_Click(object sender, EventArgs e)
        {
            //in đậm
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (richTextBox1.SelectionFont.Bold)
                {
                    newFontStyle = richTextBox1.SelectionFont.Style & ~FontStyle.Bold;
                }
                else
                {
                    newFontStyle = richTextBox1.SelectionFont.Style | FontStyle.Bold;
                }
                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, newFontStyle);
            }

        }

        private void btnInNghieng_Click(object sender, EventArgs e)
        {
            //in nghiêng
            if(richTextBox1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (richTextBox1.SelectionFont.Italic)
                {
                    newFontStyle = richTextBox1.SelectionFont.Style & ~FontStyle.Italic;
                }
                else
                {
                    newFontStyle = richTextBox1.SelectionFont.Style | FontStyle.Italic;
                }
                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, newFontStyle);
            }    
        }

        private void btnGachChan_Click(object sender, EventArgs e)
        {
            //gạch chân
            if (richTextBox1.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (richTextBox1.SelectionFont.Underline)
                {
                    newFontStyle = richTextBox1.SelectionFont.Style & ~FontStyle.Underline;
                }
                else
                {
                    newFontStyle = richTextBox1.SelectionFont.Style | FontStyle.Underline;
                }
                richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont, newFontStyle);
            }
        }
    }
}
