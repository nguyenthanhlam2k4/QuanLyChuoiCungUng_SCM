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
using System.Linq;
using System.Windows.Controls;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageDonHang : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();

        public PageDonHang()
        {
            InitializeComponent();
            LoadPhieuNX();
        }

        void LoadPhieuNX()
        {
            using (var context = new QL_SCMEntities())
            {
                var phieuList = (from nx in context.NhapXuatKhoes
                                 join k in context.Khoes on nx.MaKho equals k.MaKho into kf
                                 from k in kf.DefaultIfEmpty()

                                 join vc in context.VanChuyens on nx.MaNX equals vc.MaNX into vcf
                                 from vc in vcf.DefaultIfEmpty()

                                 select new
                                 {
                                     nx.MaNX,
                                     nx.NgayNX,
                                     nx.LoaiNX,
                                     Kho = k != null ? k.TenKho : "",
                                     TenDoiTac = nx.LoaiNX == "Nhập"
                                         ? (nx.NhaCungCap != null ? nx.NhaCungCap.TenNhaCC : "")
                                         : (nx.KhachHang != null ? nx.KhachHang.HoTen : ""),

                                     TongTien = nx.ChiTietNXes
                                                 .Select(ct => (decimal?)ct.SoLuong * (nx.LoaiNX == "Nhập"
                                                     ? ct.SanPham.GiaNhap
                                                     : ct.SanPham.GiaBan))
                                                 .Sum() ?? 0m,

                                     VanChuyen = nx.LoaiNX == "Nhập"
    ? "Đã nhận hàng"
    : (vc != null
        ? (vc.TrangThai ?? "Đang giao")
        : ((nx.VanChuyen ?? false) ? "Chưa giao" : "Chưa giao"))

                                 })
                                 .ToList();

                DG_DonHang.ItemsSource = phieuList;
            }
        }


        private void DG_DonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = DG_DonHang.SelectedItem;
            if (selected == null) return;

            var maNX = (string)selected.GetType().GetProperty("MaNX").GetValue(selected);
            var loaiNX = (string)selected.GetType().GetProperty("LoaiNX").GetValue(selected);

            var chiTiet = db.ChiTietNXes
                             .Where(ct => ct.MaNX == maNX)
                             .Select(ct => new
                             {
                                 ct.MaSP,
                                 ct.SanPham.TenSP,
                                 ct.SanPham.DonVi,
                                 ct.SoLuong,
                                 DonGia = loaiNX == "Nhập" ? ct.SanPham.GiaNhap : ct.SanPham.GiaBan,
                                 ThanhTien = ct.SoLuong * (loaiNX == "Nhập" ? ct.SanPham.GiaNhap : ct.SanPham.GiaBan)
                             })
                             .ToList();

            DG_ChiTietNX.ItemsSource = chiTiet;
        }

        private void btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            var selected = DG_DonHang.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xóa!");
                return;
            }

            var maNX = (string)selected.GetType().GetProperty("MaNX").GetValue(selected);

            if (MessageBox.Show($"Bạn có chắc muốn xóa đơn hàng {maNX} không?",
                                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var phieu = db.NhapXuatKhoes.FirstOrDefault(p => p.MaNX == maNX);
                    if (phieu != null)
                    {
                        db.ChiTietNXes.RemoveRange(phieu.ChiTietNXes);

                        db.NhapXuatKhoes.Remove(phieu);

                        db.SaveChanges();
                        MessageBox.Show("Đã xóa đơn hàng thành công!");

                        LoadPhieuNX();
                        DG_ChiTietNX.ItemsSource = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa đơn hàng: " + ex.Message);
                }
            }
        }

        private void btn_Them_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new PageNhap_XuatKho());
        }

    }
}
