using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_NV
{
    public partial class fDangNhap : Form
    {
        public fDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Mật khẩu và tên đăng nhập tạm thời
            string username = "admin";
            string password = "admin";
            // Kiểm tra tên đăng nhập và mật khẩu
            if (txtUser.Text == username && txtPassword.Text == password)
            {
                // Nếu đúng thì mở form chính và ẩn form đăng nhập
                this.Hide();
                fChinh f = new fChinh();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                // Nếu sai thì hiện thông báo lỗi
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Thoát ứng dụng
            Application.Exit();

        }
    }
}
