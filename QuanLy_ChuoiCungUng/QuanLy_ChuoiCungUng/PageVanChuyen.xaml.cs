using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageVanChuyen : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();

        public PageVanChuyen()
        {
            InitializeComponent();
            LoadDonHang();
            LoadDonViVC();
            LoadVanChuyen();
        }

        void LoadDonHang()
        {
            // Lấy danh sách Nhập/Xuất Kho có đánh dấu Vận chuyển = true
            // và chưa có trong bảng VanChuyen
            var list = db.NhapXuatKhoes
                         .Where(nx => nx.VanChuyen == true
                                   && !db.VanChuyens.Any(vc => vc.MaNX == nx.MaNX))
                         .Select(nx => new
                         {
                             nx.MaNX,
                             Display = nx.MaNX + " - " + nx.DiaChiGiao
                         })
                         .ToList();

            cb_DonHang.ItemsSource = list;
            cb_DonHang.DisplayMemberPath = "Display";
            cb_DonHang.SelectedValuePath = "MaNX";
        }

        void LoadDonViVC()
        {
            var list = db.DonViVanChuyens
                         .Select(dv => new { dv.MaDV, dv.TenDV })
                         .ToList();

            cb_DonViVC.ItemsSource = list;
            cb_DonViVC.DisplayMemberPath = "TenDV";
            cb_DonViVC.SelectedValuePath = "MaDV";
            cb_DonViVC.SelectionChanged += Cb_DonViVC_SelectionChanged;
        }

        private void Cb_DonViVC_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb_DonViVC.SelectedValue == null) return;

            string maDV = cb_DonViVC.SelectedValue.ToString();
            LoadPhuongTienTheoDonVi(maDV);
        }

        private void cb_DonHang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb_DonHang.SelectedValue == null) return;

            string maNX = cb_DonHang.SelectedValue.ToString();
            var phieu = db.NhapXuatKhoes.FirstOrDefault(nx => nx.MaNX == maNX);

            if (phieu != null)
            {
                txt_MaNX.Text = "Mã phiếu: " + phieu.MaNX;
                txt_NgayNX.Text = "Ngày: " + phieu.NgayNX.ToString("dd/MM/yyyy");
                txt_LoaiNX.Text = "Loại: " + phieu.LoaiNX;
                txt_DiaChi.Text = "Địa chỉ giao: " + phieu.DiaChiGiao;

                var tongTien = db.ChiTietNXes
                                 .Where(ct => ct.MaNX == maNX)
                                 .Select(ct => (decimal?)ct.SoLuong * (phieu.LoaiNX == "Nhập" ? ct.SanPham.GiaNhap : ct.SanPham.GiaBan))
                                 .Sum() ?? 0m;

                txt_TongTien.Text = "Tổng tiền: " + tongTien.ToString("N0");
            }
        }

        private void btn_Them_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_MaVC.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã vận chuyển");
                return;
            }
            if (cb_DonViVC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đơn vị vận chuyển");
                return;
            }
            if (cb_PhuongTien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn phương tiện giao");
                return;
            }
            if (cb_DonHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng");
                return;
            }

            string maNX = cb_DonHang.SelectedValue.ToString();

            var vanChuyen = new VanChuyen
            {
                MaVC = txt_MaVC.Text,
                MaNX = maNX,
                MaDV = cb_DonViVC.SelectedValue.ToString(),
                MaPT = cb_PhuongTien.SelectedValue.ToString(),
                TrangThai = "Đang vận chuyển",
                NgayNhan = dp_NgayNhan.SelectedDate ?? DateTime.Now,
                NgayGiao = dp_NgayGiao.SelectedDate ?? DateTime.Now.AddDays(1)
            };

            try
            {
                db.VanChuyens.Add(vanChuyen);

                // Cập nhật trạng thái phiếu
                var phieu = db.NhapXuatKhoes.FirstOrDefault(nx => nx.MaNX == maNX);
                if (phieu != null)
                {
                    phieu.VanChuyen = true;
                }

                db.SaveChanges();

                MessageBox.Show("Thêm vận chuyển thành công!");

                LoadVanChuyen();
                LoadDonHang();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu vào database: " + ex.Message);
            }
        }

        void LoadVanChuyen()
        {
            var list = db.VanChuyens
                         .Select(vc => new
                         {
                             vc.MaVC,
                             vc.MaDV,
                             DonViGiao = vc.DonViVanChuyen.TenDV,
                             vc.MaPT,
                             PhuongTienGiao = vc.PhuongTien.TenPT +
                                              (string.IsNullOrEmpty(vc.PhuongTien.BienSo) ? "" : " - " + vc.PhuongTien.BienSo),
                             vc.MaNX,
                             DiaChiGiao = vc.NhapXuatKho.DiaChiGiao,
                             LoaiNX = vc.NhapXuatKho.LoaiNX,
                             NgayNX = vc.NhapXuatKho.NgayNX,
                             vc.NgayNhan,
                             vc.NgayGiao
                         })
                         .ToList();

            dg_VanChuyen.ItemsSource = new System.Collections.ObjectModel.ObservableCollection<dynamic>(list);
        }

        private void LoadPhuongTienTheoDonVi(string maDV)
        {
            var list = db.PhuongTiens
                         .Where(pt => pt.MaDV == maDV)
                         .Select(pt => new
                         {
                             pt.MaPT,
                             Display = pt.TenPT + (string.IsNullOrEmpty(pt.BienSo) ? "" : " - " + pt.BienSo)
                         })
                         .ToList();

            cb_PhuongTien.ItemsSource = list;
            cb_PhuongTien.DisplayMemberPath = "Display";
            cb_PhuongTien.SelectedValuePath = "MaPT";
        }

        private void dg_VanChuyen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg_VanChuyen.SelectedItem == null) return;
            dynamic row = dg_VanChuyen.SelectedItem;

            txt_MaVC.Text = row.MaVC;
            cb_DonViVC.SelectedValue = row.MaDV;
            LoadPhuongTienTheoDonVi(row.MaDV);
            cb_PhuongTien.SelectedValue = row.MaPT;
            cb_DonHang.SelectedValue = row.MaNX;

            txt_MaNX.Text = "Mã phiếu: " + row.MaNX;
            txt_DiaChi.Text = "Địa chỉ giao: " + row.DiaChiGiao;
            txt_LoaiNX.Text = "Loại: " + (row.LoaiNX ?? "");

            if (row.NgayNX != null)
                txt_NgayNX.Text = "Ngày: " + ((DateTime)row.NgayNX).ToString("dd/MM/yyyy");
            else
                txt_NgayNX.Text = "Ngày: ";

            dp_NgayNhan.SelectedDate = row.NgayNhan;
            dp_NgayGiao.SelectedDate = row.NgayGiao;
        }

        private void ClearInput()
        {
            txt_MaVC.Text = "";
            cb_DonViVC.SelectedIndex = -1;
            cb_PhuongTien.ItemsSource = null;
            cb_PhuongTien.SelectedIndex = -1;
            cb_DonHang.SelectedIndex = -1;

            txt_MaNX.Text = "Mã phiếu: ";
            txt_NgayNX.Text = "Ngày: ";
            txt_LoaiNX.Text = "Loại: ";
            txt_DiaChi.Text = "Địa chỉ giao: ";
            txt_TongTien.Text = "Tổng tiền: ";
        }

        private void Btn_HoanThanh_Click(object sender, RoutedEventArgs e)
        {
            if (dg_VanChuyen.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một vận chuyển để hoàn thành!");
                return;
            }

            dynamic selectedItem = dg_VanChuyen.SelectedItem;
            string maVC = selectedItem.MaVC;

            var vc = db.VanChuyens.FirstOrDefault(v => v.MaVC == maVC);
            if (vc == null)
            {
                MessageBox.Show("Không tìm thấy bản ghi vận chuyển!");
                return;
            }

            try
            {
                // ✅ Tìm phiếu nhập xuất liên quan
                var phieu = db.NhapXuatKhoes.FirstOrDefault(nx => nx.MaNX == vc.MaNX);
                if (phieu != null)
                {
                    // Xóa chi tiết phiếu trước (nếu có ràng buộc khóa ngoại)
                    var chiTiets = db.ChiTietNXes.Where(ct => ct.MaNX == phieu.MaNX).ToList();
                    db.ChiTietNXes.RemoveRange(chiTiets);

                    // Sau đó xóa phiếu
                    db.NhapXuatKhoes.Remove(phieu);
                }

                // ✅ Xóa bản ghi vận chuyển
                db.VanChuyens.Remove(vc);

                // ✅ Lưu thay đổi
                db.SaveChanges();

                MessageBox.Show("Đơn hàng đã hoàn thành và được xóa khỏi hệ thống!");
                LoadVanChuyen();
                LoadDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn thành: " + ex.Message);
            }
        }

    }
}
