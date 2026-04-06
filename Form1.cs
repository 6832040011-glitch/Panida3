using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProductApp
{
    public partial class Form1 : Form
    {
        // สร้าง List เพื่อเก็บออบเจกต์ของ Product
        private List<Product> productList;

        public Form1()
        {
            InitializeComponent();
            productList = new List<Product>();
            
            // ตั้งค่า DataGridView
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            
            // สร้างคอลัมน์ให้กับ DataGridView
            dataGridView1.Columns.Add("IdColumn", "รหัสสินค้า");
            dataGridView1.Columns["IdColumn"].DataPropertyName = "Id";

            dataGridView1.Columns.Add("NameColumn", "ชื่อสินค้า");
            dataGridView1.Columns["NameColumn"].DataPropertyName = "Name";

            dataGridView1.Columns.Add("PriceColumn", "ราคา");
            dataGridView1.Columns["PriceColumn"].DataPropertyName = "Price";

            dataGridView1.Columns.Add("StockColumn", "จำนวนสต็อก");
            dataGridView1.Columns["StockColumn"].DataPropertyName = "Stock";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // รับค่าจาก TextBox
                string id = txtId.Text;
                string name = txtName.Text;
                decimal price = decimal.Parse(txtPrice.Text);
                int stock = int.Parse(txtStock.Text);

                // สร้าง Object จากคลาส Product
                Product newProduct = new Product(id, name, price, stock);

                // เพิ่มสินค้าเก็บไว้ใน List<Product>
                productList.Add(newProduct);

                // อัปเดต DataGridView ให้แสดงรายการสินค้าทั้งหมด
                UpdateGridView();

                // เคลียร์ค่าในหน้าจอ
                ClearInputs();
            }
            catch (FormatException)
            {
                MessageBox.Show("กรุณากรอกข้อมูลตัวเลขในช่องราคาและสต็อกให้ถูกต้อง", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGridView()
        {
            // รีเซ็ต DataSource เพื่อให้แสดงค่าล่าสุด
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = productList;
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtId.Focus();
        }
    }
}
