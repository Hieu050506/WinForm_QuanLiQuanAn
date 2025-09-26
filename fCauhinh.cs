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
    public partial class fCauhinh : Form
    {
        public fCauhinh()
        {
            InitializeComponent();
        }

        private void btnCH_Click(object sender, EventArgs e)
        {
           
            // Lấy thông tin từ các control
            string quyen = rdoWin.Checked ? "WinDow" : "Account";
            string mayIP = txtServer.Text.Trim();
            string data = txtData.Text.Trim();
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            // Ghi thông tin vào file cauhinh.txt
            string[] lines =
            {
                 $"Quyen={quyen}",
                 $"MayIP={mayIP}",
                 $"Data={data}",
                 $"User={user}",
                 $"Pass={pass}"
    };

            System.IO.File.WriteAllLines("cauhinh.txt", lines);

            MessageBox.Show("Lưu cấu hình thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    
    }
}
