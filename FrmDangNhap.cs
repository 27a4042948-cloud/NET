using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLXM
{
    public partial class FrmDangNhap : Form
    {
        private string currentCaptcha = "";

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        // Hàm Load Form xử lý kết nối dữ liệu và nạp ảnh nền
        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            try
            {
                Function.connect(); // Gọi hàm kết nối database ban đầu của bạn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Tạo mã xác thực ngẫu nhiên ban đầu
            TaoMaCaptcha();

            // Tự động load ảnh từ thư mục "Images" nằm trong thư mục debug phần mềm (bin/Debug/Images)
            try
            {
                string folderPath = System.IO.Path.Combine(Application.StartupPath, "Images");

                // Bạn đặt ảnh vào thư mục bin/Debug/Images trùng tên file bên dưới là được nhé
                picSquareImage.Image = Properties.Resources.logomacdinh;
                pnlRight.BackgroundImage = Properties.Resources.logo1;
                picLogo.Image = Properties.Resources.logo;
            }
            catch 
            {
                // Nếu chưa tạo thư mục hoặc chưa có ảnh thì bỏ qua không làm crash app
            }
        }

        // Hàm sinh chuỗi ngẫu nhiên làm mã Captcha
        private void TaoMaCaptcha()
        {
            Random rand = new Random();
            string combination = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            currentCaptcha = "";
            for (int i = 0; i < 5; i++)
            {
                currentCaptcha += combination[rand.Next(combination.Length)];
            }
            lblCaptchaImage.Text = currentCaptcha;
        }

        // Nút làm mới Captcha
        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            TaoMaCaptcha();
            txtCaptcha.Clear();
            txtCaptcha.Focus();
        }

        // Hàm xử lý nút Đăng Nhập
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu rỗng đầu vào
            if (string.IsNullOrEmpty(txtTenDangNhap.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMatKhau.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // 2. Kiểm tra mã xác thực Captcha người dùng nhập
            if (txtCaptcha.Text.Trim().ToLower() != currentCaptcha.ToLower())
            {
                MessageBox.Show("Mã xác thực không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCaptcha.Focus();
                TaoMaCaptcha(); // Đổi mã mới
                return;
            }

            // 3. Thực hiện kiểm tra tài khoản từ cơ sở dữ liệu
            string sql = $"SELECT Quyen, MaNV FROM tblTaiKhoan WHERE TenDangNhap = '{txtTenDangNhap.Text.Trim()}' AND MatKhau = '{txtMatKhau.Text.Trim()}'"; //
            DataTable tblTaiKhoan = Function.GetDataToTable(sql); //

            if (tblTaiKhoan.Rows.Count > 0) //
            {
                LuuBienHeThong.TenDangNhap = txtTenDangNhap.Text.Trim(); //
                LuuBienHeThong.QuyenDangNhap = tblTaiKhoan.Rows[0]["Quyen"].ToString(); //
                LuuBienHeThong.MaNV = tblTaiKhoan.Rows[0]["MaNV"].ToString(); //

                MessageBox.Show($"Đăng nhập thành công! Chào mừng {LuuBienHeThong.TenDangNhap}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); //

                this.DialogResult = DialogResult.OK; //
                this.Close(); //
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); //
                txtMatKhau.Clear(); //
                txtMatKhau.Focus(); //
                TaoMaCaptcha(); // Đổi mã Captcha mới khi đăng nhập sai
            }
        }

        // Hàm xử lý nút tắt form (Dấu ✕ góc trên bên phải)
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}