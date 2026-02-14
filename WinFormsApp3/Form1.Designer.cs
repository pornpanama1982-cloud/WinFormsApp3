namespace WinFormsApp3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxSave;
        private System.Windows.Forms.GroupBox groupBoxPrint;
        private System.Windows.Forms.GroupBox groupBoxData;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;

        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.TextBox txtProblem;
        private System.Windows.Forms.TextBox txtPhone;

        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.TextBox txtBrandPrint;
        private System.Windows.Forms.TextBox txtTypePrint;
        private System.Windows.Forms.TextBox txtModelPrint;
        private System.Windows.Forms.TextBox txtColorPrint;
        private System.Windows.Forms.TextBox txtSerialPrint;
        private System.Windows.Forms.TextBox txtPhonePrint;
        private System.Windows.Forms.TextBox txtRepairPrice;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxSave = new GroupBox();
            groupBoxPrint = new GroupBox();
            groupBoxData = new GroupBox();
            dataGridView1 = new DataGridView();
            pictureBox1 = new PictureBox();

            cmbBrand = new ComboBox();
            cmbType = new ComboBox();
            txtModel = new TextBox();
            txtColor = new TextBox();
            txtSerial = new TextBox();
            txtProblem = new TextBox();
            txtPhone = new TextBox();

            txtProductID = new TextBox();
            txtBrandPrint = new TextBox();
            txtTypePrint = new TextBox();
            txtModelPrint = new TextBox();
            txtColorPrint = new TextBox();
            txtSerialPrint = new TextBox();
            txtPhonePrint = new TextBox();
            txtRepairPrice = new TextBox();

            btnAdd = new Button();
            btnCalculate = new Button();
            btnDelete = new Button();

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Text = "Repair Shop System";

            // LEFT
            groupBoxSave.Text = "บันทึกข้อมูลสินค้า";
            groupBoxSave.Dock = DockStyle.Left;
            groupBoxSave.Width = 350;

            int y = 30;
            Control[] leftControls = { cmbBrand, cmbType, txtModel, txtColor, txtSerial, txtProblem, txtPhone };
            foreach (Control c in leftControls)
            {
                c.Left = 20;
                c.Top = y;
                c.Width = 300;
                y += 40;
            }
            txtProblem.Multiline = true;
            txtProblem.Height = 60;

            btnAdd.Text = "เพิ่มข้อมูล";
            btnAdd.Left = 20;
            btnAdd.Top = y + 10;
            btnAdd.Width = 300;
            btnAdd.Click += btnAdd_Click;

            groupBoxSave.Controls.AddRange(leftControls);
            groupBoxSave.Controls.Add(btnAdd);

            // RIGHT
            groupBoxPrint.Text = "พิมพ์ใบเสร็จ";
            groupBoxPrint.Dock = DockStyle.Right;
            groupBoxPrint.Width = 350;

            int y2 = 30;
            Control[] rightControls = {
                txtProductID, txtBrandPrint, txtTypePrint,
                txtModelPrint, txtColorPrint, txtSerialPrint,
                txtPhonePrint, txtRepairPrice
            };

            foreach (Control c in rightControls)
            {
                c.Left = 20;
                c.Top = y2;
                c.Width = 300;
                y2 += 40;
            }

            txtProductID.TextChanged += txtProductID_TextChanged;

            txtBrandPrint.Enabled = false;
            txtTypePrint.Enabled = false;
            txtModelPrint.Enabled = false;
            txtColorPrint.Enabled = false;
            txtSerialPrint.Enabled = false;
            txtPhonePrint.Enabled = false;

            btnCalculate.Text = "คิดเงิน";
            btnCalculate.Left = 20;
            btnCalculate.Top = y2 + 10;
            btnCalculate.Width = 140;
            btnCalculate.Click += btnCalculate_Click;

            btnDelete.Text = "ลบรายการ";
            btnDelete.Left = 180;
            btnDelete.Top = y2 + 10;
            btnDelete.Width = 140;
            btnDelete.Click += btnDelete_Click;

            groupBoxPrint.Controls.AddRange(rightControls);
            groupBoxPrint.Controls.Add(btnCalculate);
            groupBoxPrint.Controls.Add(btnDelete);

            // BOTTOM
            groupBoxData.Text = "รายการสินค้า";
            groupBoxData.Dock = DockStyle.Bottom;
            groupBoxData.Height = 220;

            dataGridView1.Dock = DockStyle.Top;
            dataGridView1.Height = 150;
            dataGridView1.ReadOnly = true;

            pictureBox1.Dock = DockStyle.Bottom;
            pictureBox1.Height = 60;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            groupBoxData.Controls.Add(dataGridView1);
            groupBoxData.Controls.Add(pictureBox1);

            this.Controls.Add(groupBoxSave);
            this.Controls.Add(groupBoxPrint);
            this.Controls.Add(groupBoxData);

            this.ResumeLayout(false);
        }
    }
}