/*
MIT License

Copyright (c) 2026 Sarayut Chaisuriya

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.
 
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

Note on dataset:
The included MalwareBazaar sample CSV has been modified:
- Limited to first 500 rows
- Header format adjusted for teaching purposes
See README.md for full details.
*/
using System;
using System.IO;
using System.Windows.Forms;

namespace FileProcessing
{
    public partial class frmTextView : Form
    {
        public frmTextView()
        {
            InitializeComponent();
        }

        private void btRead_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbFileName.Text) || !System.IO.File.Exists(tbFileName.Text))
            {
                MessageBox.Show("กรุณากรอกหรือเลือกไฟล์ก่อนครับ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string content = File.ReadAllText(tbFileName.Text);
            rtbShow.Text = content;
        }

        private void btReadCSV_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบว่าผู้ใช้เลือกไฟล์หรือยัง
            if (string.IsNullOrEmpty(tbFileName.Text) || !System.IO.File.Exists(tbFileName.Text))
            {
                MessageBox.Show("กรุณากดปุ่ม Browse เพื่อเลือกไฟล์ CSV ในเครื่องคอมพิวเตอร์ของคุณก่อนครับ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. เคลียร์ตารางเก่าออกก่อน
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();

            // 3. ดึงค่าจากกล่องข้อความชิ้นต่าง ๆ บนหน้าจอมาประมวลผลโดยตรง
            int m = 1;
            int n = int.MaxValue;
            string filterText = "";

            // ดึงค่าคำกรองค้นหาจาก textBox3
            if (this.Controls.Find("textBox3", true).Length > 0)
                filterText = ((TextBox)this.Controls.Find("textBox3", true)[0]).Text.Trim().ToLower();
            else if (this.Controls.Find("txtFilter", true).Length > 0)
                filterText = ((TextBox)this.Controls.Find("txtFilter", true)[0]).Text.Trim().ToLower();

            // ดึงค่าแถวเริ่มต้น m จาก textBox1
            string mValue = "";
            if (this.Controls.Find("textBox1", true).Length > 0) mValue = ((TextBox)this.Controls.Find("textBox1", true)[0]).Text;
            else if (this.Controls.Find("txtM", true).Length > 0) mValue = ((TextBox)this.Controls.Find("txtM", true)[0]).Text;
            if (!int.TryParse(mValue, out m) || m < 1) m = 1;

            // ดึงค่าแถวสิ้นสุด n จาก textBox2
            string nValue = "";
            if (this.Controls.Find("textBox2", true).Length > 0) nValue = ((TextBox)this.Controls.Find("textBox2", true)[0]).Text;
            else if (this.Controls.Find("txtN", true).Length > 0) nValue = ((TextBox)this.Controls.Find("txtN", true)[0]).Text;
            if (!int.TryParse(nValue, out n) || n < m) n = int.MaxValue;


            // 4. เริ่มต้นอ่านไฟล์แบบทีละบรรทัด
            using (StreamReader srReader = new StreamReader(tbFileName.Text))
            {
                string strLine;
                bool bHeaderRead = false;
                int currentDataRow = 0;

                while ((strLine = srReader.ReadLine()) != null)
                {
                    string[] strHeaders_arr = null;

                    if (strLine.StartsWith("#"))
                    {
                        if (strLine.Length > 8 && strLine.Substring(0, 8).Equals("#HEADER"))
                        {
                            strHeaders_arr = strLine.Substring(8).Split(',');
                        }
                        continue;
                    }

                    string[] strValues_arr = strLine.Split(',');

                    if (!bHeaderRead)
                    {
                        foreach (string strHeader in strValues_arr)
                        {
                            if (strHeaders_arr == null)
                                dgvData.Columns.Add(strHeader.Trim(), strHeader.Trim());
                            else
                                dgvData.Columns.Add(strHeader.Trim(), strHeaders_arr[dgvData.Columns.Count].Trim());
                        }
                        bHeaderRead = true;
                        continue;
                    }

                    currentDataRow++;

                    // ⚡ ถ้าเกินช่วงแถวสูงสุดที่กำหนด ให้หยุดอ่านไฟล์ทันที (เหมาะกับไฟล์ขนาดใหญ่)
                    if (currentDataRow > n)
                    {
                        break;
                    }

                    // 🔍 คัดกรองข้อมูลตามเงื่อนไขช่วงแถวและคีย์เวิร์ด
                    if (currentDataRow >= m && currentDataRow <= n)
                    {
                        if (string.IsNullOrEmpty(filterText) || strLine.ToLower().Contains(filterText))
                        {
                            dgvData.Rows.Add(strValues_arr);
                        }
                    }
                }
            }
        }

        private void btBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    tbFileName.Text = ofd.FileName;
                }
            }
        }

        // อีเวนต์สำรองเพื่อป้องกันไม่ให้ระบบดีไซเนอร์เออร์เรอร์
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        private void tbFileName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}