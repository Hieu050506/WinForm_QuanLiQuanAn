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
using static System.Collections.Specialized.BitVector32;

namespace QL_NV
{
    public partial class fNV : Form
    {
        // Tạo chuỗi kết nối
        string str = @"Data Source=LAPTOP-5HU8BN5O;Initial Catalog=QLCongTy;Integrated Security=True;";

        // Khai báo các đối tượng
        SqlConnection connection;
        SqlCommand command;
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable table = new DataTable();

        public fNV()
        {
            InitializeComponent();
            LoadData();
        }

        // Hàm hiển thị dữ liệu lên DataGridView
        void LoadData()
        {
            // Mở kết nối
            connection = new SqlConnection(str);
            connection.Open();
            // Lấy dữ liệu từ bảng NV
            command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ThongTinNhanVien";
            adapter.SelectCommand = command;
            table.Clear();
            adapter.Fill(table);
            dgv.DataSource = table;
            // Đóng kết nối
            connection.Close();
        }
        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Hiển thị dữ liệu lên các textbox và radiobutton khi click vào một dòng trong DataGridView
            {
                if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv.Rows[e.RowIndex];
                   txtMaNV.Text = row.Cells[0].Value.ToString();
                     txtTenNV.Text = row.Cells[1].Value.ToString();
                    dtimeNgaySinh.Value = Convert.ToDateTime(row.Cells[2].Value);

                    if (row.Cells[3].Value != null && row.Cells[3].Value.ToString().Trim().Equals("Nam", StringComparison.OrdinalIgnoreCase))// So sánh không phân biệt chữ hoa chữ thường
                    {
                        radNam.Checked = true;
                        radNu.Checked = false;
                    }
                    else
                    {
                        radNam.Checked = false;
                        radNu.Checked = true;
                    }
                    
                    txtChucVu.Text = row.Cells[4].Value.ToString();
                    txtLuong.Text = row.Cells[5].Value.ToString();

                }
            }
        }
        private void fNV_Load(object sender, EventArgs e)
        {
            // Load dữ liệu khi form được load
            LoadData();
            connection = new SqlConnection(str);
            connection.Open();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Thêm mới nhân viên
            command = connection.CreateCommand();
            string gt;
            if (radNam.Checked)
            {
                gt = "Nam";
            }
            else
            {
                gt = "Nữ";
            }
            command.CommandText = "INSERT INTO ThongTinNhanVien VALUES('" + txtMaNV.Text + "',N'" + txtTenNV.Text + "','" + dtimeNgaySinh.Value + "',N'" + gt + "',N'" + txtChucVu.Text + "','" + txtLuong.Text + "')";
                command.ExecuteNonQuery();
            connection.Close();
            LoadData();
            MessageBox.Show("Thêm thành công!");



        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            // Xoá nhân viên
            connection = new SqlConnection(str);
            connection.Open();
            command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ThongTinNhanVien WHERE MaNV='" + txtMaNV.Text + "'";
            command.ExecuteNonQuery();
            connection.Close();
            LoadData();
            MessageBox.Show("Xoá thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Sửa thông tin nhân viên
            connection = new SqlConnection(str);
            connection.Open();
            command = connection.CreateCommand();
            string gt;
            if (radNam.Checked)
            {
                gt = "Nam";
            }
            else
            {
                gt = "Nữ";
            }


            command.CommandText = "UPDATE ThongTinNhanVien SET TenNV=N'" + txtTenNV.Text + "',NgaySinh='" + dtimeNgaySinh.Value + "',GioiTinh=N'" + gt + "',ChucVu=N'" + txtChucVu.Text + "',TienLuong='" + txtLuong.Text + "' WHERE MaNV='" + txtMaNV.Text + "'";
            command.ExecuteNonQuery();
            connection.Close();
            LoadData();
            MessageBox.Show("Sửa thành công!");
        }
    }
}
