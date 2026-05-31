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

namespace QLXM
{
    public partial class Frmchinh : Form
    {
        public Frmchinh()
        {
            InitializeComponent();
        }

        private void Frmchinh_Load(object sender, EventArgs e)
        {
            try
            {
                Function.connect();
                nhânViênToolStripMenuItem.Visible = true;
                nhàCungCấpToolStripMenuItem.Visible = true;
                báoCáoKQHĐKDToolStripMenuItem.Visible = true;
                //KIỂM TRA QUYỀN ĐỂ ẨN MENU (PHÂN QUYỀN)
                string quyen = LuuBienHeThong.QuyenDangNhap.Trim().ToLower();

                if (quyen == "nhân viên" || quyen == "nhan vien")
                {
                    // Nếu là Nhân viên thường -> Ẩn các chức năng nhạy cảm của Admin
                    nhânViênToolStripMenuItem.Visible = false;   
                    nhàCungCấpToolStripMenuItem.Visible = false;    
                    báoCáoKQHĐKDToolStripMenuItem.Visible = false; 
                }
                // Nếu là "admin" thì bỏ qua điều kiện trên, hiển thị đầy đủ 100% menu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giao diện chính:\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void kháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmKhachHang frm = new FrmKhachHang();
            frm.Show();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmNhanVien frm = new FrmNhanVien();
            frm.Show();
        }

        private void nhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmNhaCungCap frm = new FrmNhaCungCap();
            frm.Show();
        }

        private void hàngHoáToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHangHoa frm = new FrmHangHoa();
            frm.Show();
        }

        private void thểLoạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTheLoai frm = new FrmTheLoai();
            frm.Show();
        }

        private void tìnhTrạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTinhTrang frm = new FrmTinhTrang();
            frm.Show();
        }

        private void màuSắcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMauSac frm = new FrmMauSac();
            frm.Show();
        }

        private void hoáĐơnNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHoaDonNhapHang frm = new FrmHoaDonNhapHang();
            frm.Show();
        }

        private void hoáĐơnBánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHoaDonBanHang frm = new FrmHoaDonBanHang();
            frm.Show();
        }

        private void báoCáoNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaoCaoNhapHang frm = new FrmBaoCaoNhapHang();
            frm.Show();
        }

        private void báoCáoBánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaoCaoBanHang frm = new FrmBaoCaoBanHang();
            frm.Show();
        }


        // HÀM XỬ LÝ SỰ KIỆN ĐĂNG XUẤT QUAY VỀ TRANG ĐĂNG NHẬP
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất tài khoản không?", "Thông báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Xóa sạch thông tin bộ nhớ đăng nhập tạm thời để bảo mật
                LuuBienHeThong.TenDangNhap = "";
                LuuBienHeThong.QuyenDangNhap = "";
                LuuBienHeThong.MaNV = "";

                // 2. Ẩn form chính hiện tại đi
                this.Hide();

                // 3. Kiểm tra xem Form Đăng nhập cũ còn nằm ẩn trong bộ nhớ ứng dụng không
                foreach (Form f in Application.OpenForms)
                {
                    if (f is FrmDangNhap)
                    {
                        f.Show(); // Nếu có thì hiển thị lại luôn
                        return;
                    }
                }

                // 4. Nếu trước đó form đăng nhập đã bị hủy hoàn toàn, tiến hành khởi tạo mới
                FrmDangNhap frmLogin = new FrmDangNhap();
                frmLogin.Show();
            }
        }

        private void báoCáoKQHĐKDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaoCaoKetQuaHoatDongKinhDoanh frm = new FrmBaoCaoKetQuaHoatDongKinhDoanh();
            frm.Show();
        }

        private void báoCáoTopSảnPhẩmTiêuThụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaoCaoTopSanPhamDuocTieuThu frm = new FrmBaoCaoTopSanPhamDuocTieuThu();
            frm.Show();
        }

        private void toáĐơnNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmTimKiemHoaDonNhapHang frm = new FrmTimKiemHoaDonNhapHang();
            frm.Show();
        }

        private void hoáĐơnBánHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmTimKiemHoaDonBanHang frm = new FrmTimKiemHoaDonBanHang();
            frm.Show();
        }

        private void kháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmTimKiemKhachHang frm = new FrmTimKiemKhachHang();
            frm.Show();
        }

        private void hàngHoáToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmTimKiemHangHoa frm = new FrmTimKiemHangHoa();
            frm.Show();
        }
    }
}
