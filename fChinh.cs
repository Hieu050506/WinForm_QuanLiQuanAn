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
    public partial class fChinh : Form
    {
        public fChinh()
        {
            InitializeComponent();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Mở form NV và ẩn đi form hiện tại

            fNV f = new fNV();
            this.Hide();
            f.ShowDialog();
            this.Show();



        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Trở về form đăng nhập
            this.Hide();
            fDangNhap f = new fDangNhap();
            f.ShowDialog();
            this.Close();
            this.Show();

        }

        private void cấuHìnhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Mở form cấu hình
            fCauhinh f = new fCauhinh();
            this.Hide();
            f.ShowDialog();
            this.Show();


        }
    }
}
