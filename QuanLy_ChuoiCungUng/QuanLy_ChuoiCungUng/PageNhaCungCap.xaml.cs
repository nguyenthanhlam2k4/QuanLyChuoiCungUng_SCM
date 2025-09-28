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
using ClosedXML.Excel;
using Microsoft.Win32;
using System.Data;

namespace QuanLy_ChuoiCungUng
{
    /// <summary>
    /// Interaction logic for PageNhaCungCap.xaml
    /// </summary>
    public partial class PageNhaCungCap : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();
        public PageNhaCungCap()
        {
            InitializeComponent();
            LoadNCC();
            LoadComboBox();
        }
        
        public void LoadNCC()
        {
            DG_NCC.ItemsSource = db.NhaCungCaps.ToList();
        }
        private void LoadComboBox()
        {
            var fields = new List<string>
    {
        "Tất cả",
        "Mã NCC",
        "Tên NCC",
        "Địa chỉ",
        "Điện thoại",
        "Email"
    };

            cb_TieuChi.ItemsSource = fields;
            cb_TieuChi.SelectedIndex = 0; 
        }

        private void Btn_Them_Click(object sender, RoutedEventArgs e)
        {
            NhaCungCap ncc = new NhaCungCap
            {
                MaNCC = txt_MaNCC.Text,
                TenNhaCC = txt_TenNCC.Text,
                DiaChi = txt_DiaChiNCC.Text,
                DienThoai = txt_DienThoaiNCC.Text,
                Email = txt_EmailNCC.Text,
            };
            db.NhaCungCaps.Add(ncc);
            db.SaveChanges();
            txt_MaNCC.Text = "";
            txt_TenNCC.Text = "";
            txt_DiaChiNCC.Text = "";
            txt_DienThoaiNCC.Text = "";
            txt_EmailNCC.Text = "";
            MessageBox.Show("Thêm thành công");
            LoadNCC();
        }

        private void Btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            NhaCungCap nccchon = DG_NCC.SelectedItem as NhaCungCap;
            if( nccchon == null)
            {
                MessageBox.Show("Hãy chọn 1 nhà cung cấp để sửa");
            }
            else
            {
                NhaCungCap ncc = db.NhaCungCaps.Find(nccchon.MaNCC);
                ncc.TenNhaCC = txt_TenNCC.Text;
                ncc.DiaChi = txt_DiaChiNCC.Text;
                ncc.DienThoai = txt_DienThoaiNCC.Text;
                ncc.Email = txt_EmailNCC.Text;
                db.SaveChanges();
                MessageBox.Show("Đã sửa thành công");
                LoadNCC();
            }
        }

        private void Btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            NhaCungCap nccchon = DG_NCC.SelectedItem as NhaCungCap;
            if (nccchon == null)
            {
                MessageBox.Show("Hãy chọn 1 nhà cung cấp để xóa");
            }
            else
            {
                // Tìm NCC trong database
                NhaCungCap ncc = db.NhaCungCaps.Find(nccchon.MaNCC);

                if (ncc == null)
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp trong cơ sở dữ liệu");
                    return;
                }

                // Kiểm tra xem NCC này có sản phẩm liên kết hay không
                bool hasSanPham = db.SanPhams.Any(sp => sp.MaNCC == ncc.MaNCC);

                if (hasSanPham)
                {
                    MessageBox.Show("Không thể xóa vì vẫn còn sản phẩm thuộc nhà cung cấp này!");
                    return;
                }

                // Nếu không còn sản phẩm thì xóa
                db.NhaCungCaps.Remove(ncc);
                db.SaveChanges();

                MessageBox.Show("Đã xóa thành công");

                // Refresh lại danh sách
                LoadNCC();

                // Clear input
                txt_MaNCC.Text = "";
                txt_TenNCC.Text = "";
                txt_DiaChiNCC.Text = "";
                txt_DienThoaiNCC.Text = "";
                txt_EmailNCC.Text = "";
            }
        }


        private void DG_NCC_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var ncc = DG_NCC.SelectedItem as NhaCungCap;
            if (ncc == null) return;
            txt_MaNCC.Text = ncc.MaNCC;
            txt_TenNCC.Text = ncc.TenNhaCC;
            txt_DiaChiNCC.Text = ncc.DiaChi;
            txt_DienThoaiNCC.Text = ncc.DienThoai;
            txt_EmailNCC.Text = ncc.Email;
        }

        private void Btn_TimKiem_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim().ToLower();
            string field = cb_TieuChi.SelectedItem?.ToString();

            var query = db.NhaCungCaps.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                if (field == "Tất cả")
                {
                    query = query.Where(ncc =>
                        ncc.MaNCC.ToLower().Contains(keyword) ||
                        ncc.TenNhaCC.ToLower().Contains(keyword) ||
                        ncc.DiaChi.ToLower().Contains(keyword) ||
                        ncc.DienThoai.ToLower().Contains(keyword) ||
                        ncc.Email.ToLower().Contains(keyword)
                    );
                }
                else if (field == "Mã NCC")
                    query = query.Where(ncc => ncc.MaNCC.ToLower().Contains(keyword));
                else if (field == "Tên NCC")
                    query = query.Where(ncc => ncc.TenNhaCC.ToLower().Contains(keyword));
                else if (field == "Địa chỉ")
                    query = query.Where(ncc => ncc.DiaChi.ToLower().Contains(keyword));
                else if (field == "Điện thoại")
                    query = query.Where(ncc => ncc.DienThoai.ToLower().Contains(keyword));
                else if (field == "Email")
                    query = query.Where(ncc => ncc.Email.ToLower().Contains(keyword));
            }

            var result = query.ToList();
            DG_NCC.ItemsSource = result;

            if (result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp!");
            }
        }

        private void Btn_TaiLai_Click(object sender, RoutedEventArgs e)
        {
            LoadNCC();
            txt_MaNCC.Text = "";
            txt_TenNCC.Text = "";
            txt_DiaChiNCC.Text = "";
            txt_DienThoaiNCC.Text = "";
            txt_EmailNCC.Text = "";
            txt_TimKiem.Text = "";
            cb_TieuChi.Text = "Tất cả";
        }

        private void Btn_Export_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Lấy danh sách NCC từ DataGrid
                var listNCC = DG_NCC.ItemsSource.Cast<NhaCungCap>().ToList();

                if (listNCC == null || listNCC.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!");
                    return;
                }

                // Tạo DataTable để đổ vào Excel
                DataTable dt = new DataTable("NhaCungCap");
                dt.Columns.Add("Mã NCC", typeof(string));
                dt.Columns.Add("Tên NCC", typeof(string));
                dt.Columns.Add("Địa chỉ", typeof(string));
                dt.Columns.Add("Điện thoại", typeof(string));
                dt.Columns.Add("Email", typeof(string));

                foreach (var ncc in listNCC)
                {
                    dt.Rows.Add(ncc.MaNCC, ncc.TenNhaCC, ncc.DiaChi, ncc.DienThoai, ncc.Email);
                }

                // Chọn nơi lưu file
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.FileName = "DanhSachNhaCungCap.xlsx";

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt, "NhaCungCap");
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

    }
}
