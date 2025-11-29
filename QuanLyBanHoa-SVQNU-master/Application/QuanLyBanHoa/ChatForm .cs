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
    public partial class ChatForm : Form
    {
        public ChatForm()
        {
            InitializeComponent();
            this.FormClosing += ChatForm_FormClosing;
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            // Lấy tin nhắn người dùng nhập
            string userMessage = inputTextBox.Text;

            // Kiểm tra nếu người dùng không nhập gì
            if (string.IsNullOrWhiteSpace(userMessage))
                return;

            // Hiển thị tin nhắn người dùng trong chatDisplay
            RichBox.AppendText("Bạn: " + userMessage + Environment.NewLine);

            // Xóa nội dung trong inputTextBox
            inputTextBox.Clear();

            // Thêm phản hồi từ hỗ trợ
            string supportReply = "Hỗ trợ: Cảm ơn bạn đã liên hệ, chúng tôi sẽ phản hồi sớm nhất có thể";
            RichBox.AppendText(supportReply + Environment.NewLine);


        }

        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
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
    
    

