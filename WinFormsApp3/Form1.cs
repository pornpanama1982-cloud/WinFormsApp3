using System;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        int runningID = 1;

        public Form1()
        {
            InitializeComponent();
            SetupGrid();
        }

        private void SetupGrid()
        {
            dataGridView1.Columns.Add("ID", "รหัสสินค้า");
            dataGridView1.Columns.Add("Brand", "ยี่ห้อ");
            dataGridView1.Columns.Add("Type", "ประเภท");
            dataGridView1.Columns.Add("Model", "รุ่น");
            dataGridView1.Columns.Add("Color", "สี");
            dataGridView1.Columns.Add("Serial", "Serial");
            dataGridView1.Columns.Add("Problem", "อาการเสีย");
            dataGridView1.Columns.Add("Phone", "เบอร์โทร");

            dataGridView1.AllowUserToAddRows = false;

            cmbBrand.Items.AddRange(new string[] { "Apple", "Samsung", "Xiaomi" });
            cmbType.Items.AddRange(new string[] { "มือถือ", "แท็บเล็ต", "โน๊ตบุ๊ค" });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbBrand.Text == "" || cmbType.Text == "" || txtModel.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบ");
                return;
            }

            string id = "R" + runningID.ToString("000");
            runningID++;

            dataGridView1.Rows.Add(
                id,
                cmbBrand.Text,
                cmbType.Text,
                txtModel.Text,
                txtColor.Text,
                txtSerial.Text,
                txtProblem.Text,
                txtPhone.Text
            );

            MessageBox.Show("เพิ่มข้อมูลสำเร็จ");
        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value.ToString() == txtProductID.Text)
                {
                    txtBrandPrint.Text = row.Cells[1].Value.ToString();
                    txtTypePrint.Text = row.Cells[2].Value.ToString();
                    txtModelPrint.Text = row.Cells[3].Value.ToString();
                    txtColorPrint.Text = row.Cells[4].Value.ToString();
                    txtSerialPrint.Text = row.Cells[5].Value.ToString();
                    txtPhonePrint.Text = row.Cells[7].Value.ToString();
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtRepairPrice.Text == "")
            {
                MessageBox.Show("กรุณาใส่ราคาซ่อม");
                return;
            }

            MessageBox.Show("ยอดชำระ: " + txtRepairPrice.Text + " บาท");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value.ToString() == txtProductID.Text)
                {
                    dataGridView1.Rows.Remove(row);
                    MessageBox.Show("ลบรายการแล้ว");
                    return;
                }
            }
        }
    }
}