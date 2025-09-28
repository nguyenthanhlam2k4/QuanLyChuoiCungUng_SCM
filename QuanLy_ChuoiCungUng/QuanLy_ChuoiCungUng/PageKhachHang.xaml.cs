using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using Microsoft.Win32;
using System.Data;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageKhachHang : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();
        public PageKhachHang()
        {
            InitializeComponent();
            LoadKH();
            LoadComboBox();
        }

        public void LoadKH()
        {
            DG_KH.ItemsSource = db.KhachHangs.ToList();
        }

        private void LoadComboBox()
        {
            var fields = new List<string>
            {
                "Tất cả",
                "Mã KH",
                "Tên KH",
                "Địa chỉ",
                "Điện thoại",
                "Email"
            };

            cb_TieuChi.ItemsSource = fields;
            cb_TieuChi.SelectedIndex = 0;
        }

        private void btn_Them_Click(object sender, RoutedEventArgs e)
        {
            KhachHang kh = new KhachHang
            {
                MaKH = txt_MaKH.Text,
                HoTen = txt_TenNKH.Text,
                DiaChi = txt_DiaChiKH.Text,
                DienThoai = txt_DienThoaiKH.Text,
                Email = txt_EmailKH.Text,
            };
            db.KhachHangs.Add(kh);
            db.SaveChanges();
            ClearInput();
            MessageBox.Show("Thêm thành công");
            LoadKH();
        }

        private void btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            if (DG_KH.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng trong bảng trước khi sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string maKH = txt_MaKH.Text;
            var kh = db.KhachHangs.Find(maKH);
            if (kh != null)
            {
                kh.HoTen = txt_TenNKH.Text;
                kh.DiaChi = txt_DiaChiKH.Text;
                kh.DienThoai = txt_DienThoaiKH.Text;
                kh.Email = txt_EmailKH.Text;
                db.SaveChanges();
                MessageBox.Show("Sửa thành công");
                LoadKH();
                ClearInput();
            }
        }

        private void btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            if (DG_KH.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng trong bảng trước khi xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string maKH = txt_MaKH.Text;
            var kh = db.KhachHangs.Find(maKH);
            if (kh != null)
            {
                db.KhachHangs.Remove(kh);
                db.SaveChanges();
                MessageBox.Show("Xóa thành công");
                LoadKH();
                ClearInput();
            }
        }


        private void DG_KH_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var kh = DG_KH.SelectedItem as KhachHang;
            if (kh == null) return;
            txt_MaKH.Text = kh.MaKH;
            txt_TenNKH.Text = kh.HoTen;
            txt_DiaChiKH.Text = kh.DiaChi;
            txt_DienThoaiKH.Text = kh.DienThoai;
            txt_EmailKH.Text = kh.Email;
        }

        private void btn_TimKiem_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim().ToLower();
            string field = cb_TieuChi.SelectedItem?.ToString();

            var query = db.KhachHangs.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                if (field == "Tất cả")
                {
                    query = query.Where(kh =>
                        kh.MaKH.ToLower().Contains(keyword) ||
                        kh.HoTen.ToLower().Contains(keyword) ||
                        kh.DiaChi.ToLower().Contains(keyword) ||
                        kh.DienThoai.ToLower().Contains(keyword) ||
                        kh.Email.ToLower().Contains(keyword)
                    );
                }
                else if (field == "Mã KH")
                    query = query.Where(kh => kh.MaKH.ToLower().Contains(keyword));
                else if (field == "Tên KH")
                    query = query.Where(kh => kh.HoTen.ToLower().Contains(keyword));
                else if (field == "Địa chỉ")
                    query = query.Where(kh => kh.DiaChi.ToLower().Contains(keyword));
                else if (field == "Điện thoại")
                    query = query.Where(kh => kh.DienThoai.ToLower().Contains(keyword));
                else if (field == "Email")
                    query = query.Where(kh => kh.Email.ToLower().Contains(keyword));
            }

            var result = query.ToList();
            DG_KH.ItemsSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng nào phù hợp!");
            }
        }

        private void btn_TaiLai_Click(object sender, RoutedEventArgs e)
        {
            LoadKH();
            ClearInput();
            txt_TimKiem.Text = "";
            cb_TieuChi.Text = "Tất cả";
        }

        private void btn_Export_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var listKH = DG_KH.ItemsSource.Cast<KhachHang>().ToList();

                if (listKH == null || listKH.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!");
                    return;
                }

                DataTable dt = new DataTable("KhachHang");
                dt.Columns.Add("Mã KH", typeof(string));
                dt.Columns.Add("Tên KH", typeof(string));
                dt.Columns.Add("Địa chỉ", typeof(string));
                dt.Columns.Add("Điện thoại", typeof(string));
                dt.Columns.Add("Email", typeof(string));

                foreach (var kh in listKH)
                {
                    dt.Rows.Add(kh.MaKH, kh.HoTen, kh.DiaChi, kh.DienThoai, kh.Email);
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.FileName = "DanhSachKhachHang.xlsx";

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "KhachHang");
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            txt_MaKH.Text = "";
            txt_TenNKH.Text = "";
            txt_DiaChiKH.Text = "";
            txt_DienThoaiKH.Text = "";
            txt_EmailKH.Text = "";
        }
    }
}
