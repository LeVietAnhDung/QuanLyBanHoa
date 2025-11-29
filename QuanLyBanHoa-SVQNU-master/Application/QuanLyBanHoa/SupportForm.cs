using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHoa
{
    public partial class SupportForm : Form
    {
        public SupportForm()
        {
            InitializeComponent();
            this.FormClosing += SupportForm_FormClosing;  // Đăng ký sự kiện FormClosing cho SupportForm
        }

        private void Hotro_Load(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Bắt đầu trò chuyện với hỗ trợ khách hàng!");

            ChatForm chatForm = new ChatForm();
            chatForm.ShowDialog();  // Hiển thị Form dưới dạng hộp thoại

        }

        private void SupportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Hiển thị hộp thoại xác nhận khi người dùng cố gắng đóng form
            DialogResult result = MessageBox.Show("Bạn có thật sự muốn đăng xuất?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            // Nếu người dùng chọn "Cancel", ngừng việc đóng form
            if (result == DialogResult.Cancel)
            {
                e.Cancel = true; // Ngừng việc đóng form
            }
        }
    }
    }

