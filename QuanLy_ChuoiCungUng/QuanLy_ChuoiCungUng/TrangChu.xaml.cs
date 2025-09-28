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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLy_ChuoiCungUng
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class TrangChu : Window
    {
        public TrangChu()
        {
            InitializeComponent();
            MainFrame.Navigate(new PageWelcome());
        }

        private void BtnNCC_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageNhaCungCap());
        }

        private void BtnSP_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageSanPham());
        }

        private void BtnNX_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageNhap_XuatKho());
        }

        private void BtnKH_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageKhachHang());
        }

        private void BtnDH_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageDonHang());
        }

        private void BtnVC_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageVanChuyen());
        }

        private void BtnBC_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageBaoCao());
        }

        private void BtnCTDH_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_ThemKho_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageKho());
        }

        private void Btn_LogOut_Click(object sender, RoutedEventArgs e)
        {
            DangNhap dangnhap = new DangNhap();
            dangnhap.Show();
            this.Close();
        }

        private void Btn_TonKho_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageTonKho());
        }

        private void Btn_DonViVanChuyen_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageDonViVanChuyen());
        }

        private void Btn_PhuongTien_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PagePhuongTien());
        }
    }
}
