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
    public partial class ProductDetailWindow : Window
    {
        public ProductDetailWindow(string maSP, string tenSP, string tenNCC, string tenKho, int soLuong, DateTime ngayCapNhat)
        {
            InitializeComponent();

            txt_MaSP.Text = maSP;
            txt_TenSP.Text = tenSP;
            txt_NCC.Text = tenNCC;
            txt_Kho.Text = tenKho;
            txt_SoLuong.Text = soLuong.ToString();
            txt_NgayCapNhat.Text = ngayCapNhat.ToString("dd/MM/yyyy HH:mm");
        }

        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
