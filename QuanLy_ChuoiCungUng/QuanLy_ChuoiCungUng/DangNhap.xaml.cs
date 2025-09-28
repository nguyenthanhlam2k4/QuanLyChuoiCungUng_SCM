using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace QuanLy_ChuoiCungUng
{
    /// <summary>
    /// Interaction logic for DangNhap.xaml
    /// </summary>
    public partial class DangNhap : Window
    {
        private int dem = 0;
        public DangNhap()
        {
            InitializeComponent();
        }

        private void Btn_DangNhap_Click(object sender, RoutedEventArgs e)
        {
            string taiKhoan = txtTK.Text.Trim();
            string matKhau = txtMK.Password;

            if (taiKhoan == "admin" && matKhau == "123456")
            {
                lblThongBao.Content = "Đăng nhập thành công!";
                lblThongBao.Foreground = System.Windows.Media.Brushes.Green;

                TrangChu main = new TrangChu();
                main.Show();
                this.Hide();
            }
            else
            {
                dem++;
                lblThongBao.Content = $"Sai tài khoản hoặc mật khẩu. Lần {dem}/3";
                lblThongBao.Foreground = System.Windows.Media.Brushes.Red;
                txtTK.Text = "";
                txtMK.Password = "";

                if (dem >= 3)
                {
                    lblThongBao.Content = "Bạn đã nhập sai 3 lần. Ứng dụng sẽ thoát.";
                    Application.Current.Shutdown();
                }
            }
        }

        private void Btn_Thoat_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
