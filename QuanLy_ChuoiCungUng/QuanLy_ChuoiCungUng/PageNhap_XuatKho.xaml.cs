using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageNhap_XuatKho : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();
        List<SanPham> spList;
        List<ChiTietNXView> chiTietTam = new List<ChiTietNXView>();

        public PageNhap_XuatKho()
        {
            InitializeComponent();
            LoadKho();
            LoadSanPham();
            DG_ChiTiet.ItemsSource = chiTietTam;
        }

        void LoadKho()
        {
            cb_Kho.ItemsSource = db.Khoes.ToList();
            cb_Kho.DisplayMemberPath = "TenKho";
            cb_Kho.SelectedValuePath = "MaKho";
        }

        void LoadSanPham()
        {
            spList = db.SanPhams.ToList();
        }

        private void Btn_ThemSP_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ chọn sản phẩm
            ProductSelectionWindow win = new ProductSelectionWindow(spList);
            if (win.ShowDialog() == true)
            {
                var sp = win.SelectedProduct;

                // Kiểm tra xem sản phẩm đã tồn tại trong chiTietTam chưa
                var existing = chiTietTam.FirstOrDefault(c => c.MaSP == sp.MaSP);
                if (existing != null)
                {
                    // Nếu đã có, tăng số lượng lên 1
                    existing.SoLuong += 1;
                }
                else
                {
                    // Nếu chưa có, thêm mới với số lượng = 1
                    chiTietTam.Add(new ChiTietNXView
                    {
                        MaSP = sp.MaSP,
                        TenSP = sp.TenSP,
                        DonVi = sp.DonVi,
                        SoLuong = 1,
                        GiaNhap = sp.GiaNhap,  // thêm
                        GiaBan = sp.GiaBan     // thêm
                    });
                }

                // Cập nhật DataGrid
                DG_ChiTiet.ItemsSource = null;
                DG_ChiTiet.ItemsSource = chiTietTam;
            }
        }

        private void cb_LoaiNX_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb_LoaiNX.SelectedItem is ComboBoxItem selectedItem)
            {
                string loaiNX = selectedItem.Content.ToString();

                if (loaiNX == "Nhập")
                {
                    lbl_DoiTac.Content = "Nhà cung cấp:";
                    cb_DoiTac.ItemsSource = db.NhaCungCaps.ToList();
                    cb_DoiTac.DisplayMemberPath = "TenNhaCC";   // cột hiển thị
                    cb_DoiTac.SelectedValuePath = "MaNCC";    // giá trị chọn
                }
                else if (loaiNX == "Xuất")
                {
                    lbl_DoiTac.Content = "Khách hàng:";
                    cb_DoiTac.ItemsSource = db.KhachHangs.ToList();
                    cb_DoiTac.DisplayMemberPath = "HoTen";    // cột hiển thị
                    cb_DoiTac.SelectedValuePath = "MaKH";     // giá trị chọn
                }
            }
        }


        private void Btn_XoaSP_Click(object sender, RoutedEventArgs e)
        {
            if (DG_ChiTiet.SelectedItem != null)
            {
                chiTietTam.Remove(DG_ChiTiet.SelectedItem as ChiTietNXView);
                DG_ChiTiet.Items.Refresh();
            }
        }

        private void Btn_LuuPhieu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // --- kiểm tra dữ liệu đầu vào ---
                if (string.IsNullOrEmpty(txt_MaNX.Text) || cb_Kho.SelectedValue == null ||
                    cb_LoaiNX.SelectedItem == null || cb_DoiTac.SelectedValue == null)
                {
                    MessageBox.Show("Nhập đầy đủ thông tin phiếu và đối tác!");
                    return;
                }

                string loaiNX = ((ComboBoxItem)cb_LoaiNX.SelectedItem).Content.ToString();
                string maKho = cb_Kho.SelectedValue.ToString();
                string maDoiTac = cb_DoiTac.SelectedValue.ToString();

                if (db.NhapXuatKhoes.Any(p => p.MaNX == txt_MaNX.Text))
                {
                    MessageBox.Show("Mã phiếu đã tồn tại. Vui lòng nhập mã khác!");
                    return;
                }

                if (chiTietTam.Count == 0)
                {
                    MessageBox.Show("Chưa có sản phẩm nào trong phiếu!");
                    return;
                }

                // --- kiểm tra tồn kho trước khi tạo phiếu ---
                foreach (var ct in chiTietTam)
                {
                    if (string.IsNullOrEmpty(ct.MaSP) || ct.SoLuong <= 0)
                    {
                        MessageBox.Show("Vui lòng chọn sản phẩm và nhập số lượng > 0!");
                        return;
                    }

                    if (loaiNX == "Xuất")
                    {
                        var ton = db.TonKhoes.FirstOrDefault(t => t.MaKho == maKho && t.MaSP == ct.MaSP);
                        int slTon = ton != null ? (ton.SoLuong ?? 0) : 0;
                        if (ct.SoLuong > slTon)
                        {
                            MessageBox.Show($"Sản phẩm {ct.TenSP} chỉ còn {slTon} trong kho. Không thể xuất vượt quá tồn kho!");
                            return;
                        }
                    }
                }

                // --- gộp sản phẩm trùng và lấy giá nhập / giá bán ---
                var chiTietGop = chiTietTam
                    .GroupBy(c => c.MaSP)
                    .Select(g => new ChiTietNXView
                    {
                        MaSP = g.Key,
                        TenSP = g.First().TenSP,
                        DonVi = g.First().DonVi,
                        SoLuong = g.Sum(x => x.SoLuong),
                        GiaNhap = g.First().GiaNhap,
                        GiaBan = g.First().GiaBan
                    }).ToList();

                // --- tạo phiếu ---
                bool vanChuyen = (cb_VanChuyen.SelectedItem as ComboBoxItem)?.Content.ToString() == "Có";
                var phieu = new NhapXuatKho
                {
                    MaNX = txt_MaNX.Text,
                    MaKho = maKho,
                    NgayNX = dp_NgayNX.SelectedDate ?? DateTime.Now,
                    LoaiNX = loaiNX,
                    MaNCC = loaiNX == "Nhập" ? maDoiTac : null,
                    MaKH = loaiNX == "Xuất" ? maDoiTac : null,
                    VanChuyen = vanChuyen,
                    DiaChiGiao = txt_DiaChiGiao.Text
                };
                db.NhapXuatKhoes.Add(phieu);

                // --- thêm chi tiết & cập nhật tồn kho ---
                foreach (var item in chiTietGop)
                {
                    db.ChiTietNXes.Add(new ChiTietNX
                    {
                        MaNX = phieu.MaNX,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong,
                    });

                    var ton = db.TonKhoes.FirstOrDefault(t => t.MaKho == maKho && t.MaSP == item.MaSP);
                    if (ton == null)
                    {
                        if (loaiNX == "Nhập")
                        {
                            db.TonKhoes.Add(new TonKho
                            {
                                MaKho = maKho,
                                MaSP = item.MaSP,
                                SoLuong = item.SoLuong,
                                NgayCapNhat = DateTime.Now
                            });
                        }
                    }
                    else
                    {
                        ton.SoLuong = loaiNX == "Nhập" ? ton.SoLuong + item.SoLuong : ton.SoLuong - item.SoLuong;
                        ton.NgayCapNhat = DateTime.Now;
                    }
                }

                // --- lưu ---
                db.SaveChanges();

                MessageBox.Show("Lưu phiếu thành công!");

                // --- RESET FORM SAU KHI LƯU ---
                txt_MaNX.Clear();
                cb_Kho.SelectedIndex = -1;
                cb_LoaiNX.SelectedIndex = -1;
                cb_DoiTac.ItemsSource = null;
                cb_VanChuyen.SelectedIndex = -1;
                txt_DiaChiGiao.Clear();
                chiTietTam.Clear();
                DG_ChiTiet.ItemsSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu: " + ex.Message);
            }
        }






        private void Btn_Huy_Click(object sender, RoutedEventArgs e)
        {
            chiTietTam.Clear();
            DG_ChiTiet.Items.Refresh();
        }

        private void Btn_LichSu_Click(object sender, RoutedEventArgs e)
        {
            var lichSuPage = new PageDonHang();

            // Hiển thị PageLichSuPhieu trong Frame
            if (Application.Current.MainWindow.FindName("MainFrame") is Frame frame)
            {
                frame.Navigate(lichSuPage);
            }
        }

        private void Btn_TaiLai_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_TimKiem_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Cb_TieuChi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
