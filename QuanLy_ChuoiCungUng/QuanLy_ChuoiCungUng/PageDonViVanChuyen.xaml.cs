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
    /// Interaction logic for PageDonViVanChuyen.xaml
    /// </summary>
    public partial class PageDonViVanChuyen : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();

        public PageDonViVanChuyen()
        {
            InitializeComponent();
            LoadDonViVC();
        }

        // Load danh sách đơn vị vào DataGrid
        void LoadDonViVC()
        {
            dg_DonViVC.ItemsSource = db.DonViVanChuyens.ToList();
        }

        // Khi chọn một dòng trong DataGrid, hiển thị lên TextBox
        private void dg_DonViVC_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg_DonViVC.SelectedItem == null) return;

            DonViVanChuyen selected = dg_DonViVC.SelectedItem as DonViVanChuyen;
            txt_MaDV.Text = selected.MaDV;
            txt_TenDV.Text = selected.TenDV;
            txt_DiaChi.Text = selected.DiaChi;
            txt_SDT.Text = selected.SDT;
        }

        // Thêm đơn vị mới
        private void btn_Them_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaDV.Text) || string.IsNullOrWhiteSpace(txt_TenDV.Text))
            {
                MessageBox.Show("Mã và Tên đơn vị không được để trống!");
                return;
            }

            // Kiểm tra trùng Mã DV
            var existing = db.DonViVanChuyens.Find(txt_MaDV.Text);
            if (existing != null)
            {
                MessageBox.Show("Mã đơn vị đã tồn tại!");
                return;
            }

            DonViVanChuyen dv = new DonViVanChuyen
            {
                MaDV = txt_MaDV.Text,
                TenDV = txt_TenDV.Text,
                DiaChi = txt_DiaChi.Text,
                SDT = txt_SDT.Text
            };

            db.DonViVanChuyens.Add(dv);
            db.SaveChanges();  // Tự lưu

            MessageBox.Show("Thêm đơn vị thành công!");
            LoadDonViVC();
            ClearTextBox();
        }

        // Sửa đơn vị
        private void btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaDV.Text)) return;

            var dv = db.DonViVanChuyens.Find(txt_MaDV.Text);
            if (dv != null)
            {
                dv.TenDV = txt_TenDV.Text;
                dv.DiaChi = txt_DiaChi.Text;
                dv.SDT = txt_SDT.Text;

                db.SaveChanges();
                MessageBox.Show("Cập nhật thành công!");
                LoadDonViVC();
                ClearTextBox();
            }
        }

        // Xóa đơn vị
        private void btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaDV.Text)) return;

            var dv = db.DonViVanChuyens.Find(txt_MaDV.Text);
            if (dv != null)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    db.DonViVanChuyens.Remove(dv);
                    db.SaveChanges();
                    LoadDonViVC();
                    ClearTextBox();
                    MessageBox.Show("Xóa thành công!");
                }
            }
        }

        // Xóa dữ liệu TextBox
        private void ClearTextBox()
        {
            txt_MaDV.Clear();
            txt_TenDV.Clear();
            txt_DiaChi.Clear();
            txt_SDT.Clear();
        }

        // Khi chọn dòng trong DataGrid
        private void Dg_DonViVC_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (dg_DonViVC.SelectedItem == null) return;

            // Ép kiểu đối tượng được chọn sang DonViVanChuyen
            DonViVanChuyen selected = dg_DonViVC.SelectedItem as DonViVanChuyen;

            // Điền dữ liệu vào TextBox
            txt_MaDV.Text = selected.MaDV;
            txt_TenDV.Text = selected.TenDV;
            txt_DiaChi.Text = selected.DiaChi;
            txt_SDT.Text = selected.SDT;
        }
    }
}
