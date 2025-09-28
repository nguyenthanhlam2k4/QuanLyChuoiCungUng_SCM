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
    public partial class PagePhuongTien : Page
    {
        private readonly QL_SCMEntities db = new QL_SCMEntities();

        public PagePhuongTien()
        {
            InitializeComponent();
            LoadLoaiPT();
            LoadDonViVC();
            LoadPhuongTien();
        }

        private void LoadLoaiPT()
        {
            cb_LoaiPT.Items.Clear();
            string[] loai = { "Xe máy", "Xe đạp", "Máy bay", "Tàu hỏa", "Tàu thủy", "Xe tải", "Xe khách" };
            cb_LoaiPT.ItemsSource = loai;
        }

        private void LoadDonViVC()
        {
            cb_DonViVC.ItemsSource = null;
            var list = db.DonViVanChuyens.Select(dv => new { dv.MaDV, dv.TenDV }).ToList();
            cb_DonViVC.ItemsSource = list;
            cb_DonViVC.DisplayMemberPath = "TenDV";
            cb_DonViVC.SelectedValuePath = "MaDV";
        }

        private void LoadPhuongTien()
        {
            var list = db.PhuongTiens.Select(pt => new
            {
                pt.MaPT,
                pt.TenPT,
                pt.LoaiPT,
                pt.BienSo,
                pt.MaDV,
                TenDV = pt.DonViVanChuyen.TenDV
            }).ToList();
            dg_PhuongTien.ItemsSource = list;
        }

        private void cb_LoaiPT_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string loai = cb_LoaiPT.SelectedItem?.ToString();

            // Các loại phương tiện KHÔNG có biển số
            string[] khongCoBienSo = { "Xe đạp", "Máy bay", "Tàu hỏa", "Tàu thủy" };

            if (khongCoBienSo.Contains(loai))
            {
                txt_BienSo.Text = "";
                txt_BienSo.IsEnabled = false;
            }
            else
            {
                txt_BienSo.IsEnabled = true;
            }
        }

        private void dg_PhuongTien_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg_PhuongTien.SelectedItem == null) return;
            dynamic row = dg_PhuongTien.SelectedItem;

            txt_MaPT.Text = row.MaPT;
            txt_TenPT.Text = row.TenPT;
            cb_LoaiPT.SelectedItem = row.LoaiPT;
            txt_BienSo.Text = row.BienSo ?? "Không có";
            cb_DonViVC.SelectedValue = row.MaDV;
        }

        private void btn_Them_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaPT.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã PT");
                return;
            }

            if (cb_LoaiPT.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại phương tiện");
                return;
            }

            if (cb_DonViVC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đơn vị vận chuyển");
                return;
            }

            // Kiểm tra bắt buộc nhập biển số nếu phương tiện có biển số
            string loai = cb_LoaiPT.SelectedItem.ToString();
            string[] coBienSo = { "Xe máy", "Xe tải", "Xe khách" };
            if (coBienSo.Contains(loai) && string.IsNullOrWhiteSpace(txt_BienSo.Text))
            {
                MessageBox.Show("Loại phương tiện này yêu cầu nhập biển số!");
                return;
            }

            if (db.PhuongTiens.Any(pt => pt.MaPT == txt_MaPT.Text))
            {
                MessageBox.Show("Mã PT đã tồn tại!");
                return;
            }

            var ptMoi = new PhuongTien
            {
                MaPT = txt_MaPT.Text,
                TenPT = txt_TenPT.Text,
                LoaiPT = loai,
                BienSo = txt_BienSo.IsEnabled ? txt_BienSo.Text : null,
                MaDV = cb_DonViVC.SelectedValue.ToString()
            };

            db.PhuongTiens.Add(ptMoi);
            db.SaveChanges();
            LoadPhuongTien();
            ClearInput();
        }

        // Khi sửa
        private void btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            var pt = db.PhuongTiens.FirstOrDefault(p => p.MaPT == txt_MaPT.Text);
            if (pt == null)
            {
                MessageBox.Show("Không tìm thấy phương tiện!");
                return;
            }

            string loai = cb_LoaiPT.SelectedItem?.ToString();
            string[] coBienSo = { "Xe máy", "Xe tải", "Xe khách" };
            if (coBienSo.Contains(loai) && string.IsNullOrWhiteSpace(txt_BienSo.Text))
            {
                MessageBox.Show("Loại phương tiện này yêu cầu nhập biển số!");
                return;
            }

            pt.TenPT = txt_TenPT.Text;
            pt.LoaiPT = loai;
            pt.BienSo = txt_BienSo.IsEnabled ? txt_BienSo.Text : null;
            pt.MaDV = cb_DonViVC.SelectedValue?.ToString();

            db.SaveChanges();
            LoadPhuongTien();
            ClearInput();
        }

        private void btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaPT.Text)) return;

            var pt = db.PhuongTiens.FirstOrDefault(p => p.MaPT == txt_MaPT.Text);
            if (pt == null)
            {
                MessageBox.Show("Không tìm thấy phương tiện!");
                return;
            }

            // Hỏi người dùng trước khi xóa
            var result = MessageBox.Show("Bạn có chắc muốn xóa phương tiện này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                db.PhuongTiens.Remove(pt);
                db.SaveChanges();
                LoadPhuongTien();
                ClearInput();
            }
        }

        private void ClearInput()
        {
            txt_MaPT.Text = "";
            txt_TenPT.Text = "";
            txt_BienSo.Text = "";
            cb_LoaiPT.SelectedIndex = -1;
            cb_DonViVC.SelectedIndex = -1;
            txt_BienSo.IsEnabled = true;
        }

    }
}
