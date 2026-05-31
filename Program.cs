using System;
using System.Windows.Forms;

namespace QLXM
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            FrmDangNhap frmDN = new FrmDangNhap();
            if (frmDN.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Frmchinh());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}