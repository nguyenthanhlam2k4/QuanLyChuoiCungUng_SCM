using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageBaoCao : Page
    {
        private readonly QL_SCMEntities db = new QL_SCMEntities();

        public PageBaoCao()
        {
            InitializeComponent();
        }

        private void Btn_XemBaoCao_Click(object sender, RoutedEventArgs e)
        {
            int idx = cbLoaiBaoCao.SelectedIndex;
            if (idx == 0) LoadDoanhThuTheoThang();
            else if (idx == 1) LoadTonKho();
            else if (idx == 2) LoadTopSanPham();
            else if (idx == 3) LoadVanChuyen();
            else if (idx == 4) LoadKhachHang();
            else if (idx == 5) LoadNhaCungCap();
        }

        private void LoadDoanhThuTheoThang()
        {
            var data = db.ChiTietNXes
            .Join(db.NhapXuatKhoes,
                  ct => ct.MaNX,
                  nx => nx.MaNX,
                  (ct, nx) => new { nx.NgayNX, nx.LoaiNX, ct.SoLuong, ct.MaSP })
            .Where(x => x.LoaiNX == "Xuất")
            .Join(db.SanPhams,
                  t => t.MaSP,
                  sp => sp.MaSP,
                  (t, sp) => new { t.NgayNX, t.SoLuong, GiaBan = sp.GiaBan ?? 0m })
            .GroupBy(x => new { Year = x.NgayNX.Year, Month = x.NgayNX.Month })
            .Select(g => new
            {
                Nam = g.Key.Year,
                Thang = g.Key.Month,
                DoanhThu = g.Sum(x => (decimal)x.SoLuong * x.GiaBan)
            })
            .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
            .ToList();


            DG_BaoCao.ItemsSource = data;

            if (data == null || data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu doanh thu (phiếu Xuất).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Doanh thu theo tháng" };
            var columnSeries = new ColumnSeries
            {
                IsStacked = false,
                StrokeThickness = 1,
                LabelFormatString = "{0:N0}"
            };

            var catAxis = new CategoryAxis { Position = AxisPosition.Bottom, Angle = 45 };
            var valueAxis = new LinearAxis { Position = AxisPosition.Left, Title = "Doanh thu (VND)" };

            foreach (var item in data)
            {
                columnSeries.Items.Add(new ColumnItem((double)item.DoanhThu));
                catAxis.Labels.Add($"{item.Thang}/{item.Nam}");
            }

            model.Axes.Add(catAxis);
            model.Axes.Add(valueAxis);
            model.Series.Add(columnSeries);

            PlotViewBaoCao.Model = model;
        }

        private void LoadTonKho()
        {
            var data = db.TonKhoes
                .Join(db.SanPhams,
                      tk => tk.MaSP,
                      sp => sp.MaSP,
                      (tk, sp) => new
                      {
                          MaSP = sp.MaSP,
                          TenSP = sp.TenSP,
                          SoLuong = tk.SoLuong ?? 0
                      })
                .Where(x => x.SoLuong > 0)
                .ToList();

            DG_BaoCao.ItemsSource = data;

            if (data == null || data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu tồn kho.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Tồn kho theo sản phẩm" };
            var pie = new PieSeries
            {
                StrokeThickness = 1.0,
                InsideLabelPosition = 0.6,
                AngleSpan = 360,
                StartAngle = 0
            };

            var top = data.OrderByDescending(d => d.SoLuong).Take(12).ToList();
            var othersSum = data.OrderByDescending(d => d.SoLuong).Skip(12).Sum(d => d.SoLuong);

            foreach (var item in top)
            {
                pie.Slices.Add(new PieSlice(item.TenSP ?? item.MaSP, (double)item.SoLuong));
            }

            if (othersSum > 0)
            {
                pie.Slices.Add(new PieSlice("Khác", (double)othersSum));
            }

            model.Series.Add(pie);
            PlotViewBaoCao.Model = model;
        }

      
        private void LoadTopSanPham()
        {
            var data = db.ChiTietNXes
                .Join(db.NhapXuatKhoes,
                      ct => ct.MaNX,
                      nx => nx.MaNX,
                      (ct, nx) => new { ct.MaSP, ct.SoLuong, nx.LoaiNX })
                .Where(x => x.LoaiNX == "Xuất")
                .Join(db.SanPhams,
                      t => t.MaSP,
                      sp => sp.MaSP,
                      (t, sp) => new { sp.MaSP, sp.TenSP, t.SoLuong })
                .GroupBy(x => new { x.MaSP, x.TenSP })
                .Select(g => new
                {
                    MaSP = g.Key.MaSP,
                    TenSP = g.Key.TenSP,
                    TongSoLuong = g.Sum(x => x.SoLuong)
                })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(10)
                .ToList();

            DG_BaoCao.ItemsSource = data;

            if (data == null || data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu bán hàng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Top sản phẩm bán chạy (Top 10)" };
            var col = new ColumnSeries { StrokeThickness = 1, LabelFormatString = "{0:N0}" };
            var catAxis = new CategoryAxis { Position = AxisPosition.Bottom, Angle = 45 };
            var valAxis = new LinearAxis { Position = AxisPosition.Left, Title = "Số lượng" };

            foreach (var item in data)
            {
                col.Items.Add(new ColumnItem((double)item.TongSoLuong));
                catAxis.Labels.Add(string.IsNullOrEmpty(item.TenSP) ? item.MaSP : item.TenSP);
            }

            model.Axes.Add(catAxis);
            model.Axes.Add(valAxis);
            model.Series.Add(col);

            PlotViewBaoCao.Model = model;
        }

        private void LoadVanChuyen()
        {
            var data = db.NhapXuatKhoes
                .Where(nx => nx.LoaiNX == "Xuất" && nx.VanChuyen == true)
                .GroupBy(nx => new { nx.NgayNX.Year, nx.NgayNX.Month })
                .Select(g => new
                {
                    Nam = g.Key.Year,
                    Thang = g.Key.Month,
                    SoDonVC = g.Count()
                })
                .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
                .ToList();

            DG_BaoCao.ItemsSource = data;

            if (data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu vận chuyển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Số đơn vận chuyển theo tháng" };
            var col = new ColumnSeries { LabelFormatString = "{0:N0}" };
            var catAxis = new CategoryAxis { Position = AxisPosition.Bottom, Angle = 45 };
            var valAxis = new LinearAxis { Position = AxisPosition.Left, Title = "Số đơn VC" };

            foreach (var item in data)
            {
                col.Items.Add(new ColumnItem(item.SoDonVC));
                catAxis.Labels.Add($"{item.Thang}/{item.Nam}");
            }

            model.Axes.Add(catAxis);
            model.Axes.Add(valAxis);
            model.Series.Add(col);

            PlotViewBaoCao.Model = model;
        }

        private void LoadKhachHang()
        {
            var data = db.NhapXuatKhoes
                .Where(nx => nx.LoaiNX == "Xuất" && nx.MaKH != null)
                .Join(db.ChiTietNXes,
                      nx => nx.MaNX,
                      ct => ct.MaNX,
                      (nx, ct) => new { nx.MaKH, ct.MaSP, ct.SoLuong })
                .Join(db.SanPhams,
                      t => t.MaSP,
                      sp => sp.MaSP,
                      (t, sp) => new { t.MaKH, t.SoLuong, GiaBan = sp.GiaBan ?? 0m })
                .Join(db.KhachHangs,
                      x => x.MaKH,
                      kh => kh.MaKH,
                      (x, kh) => new { kh.HoTen, ThanhTien = x.SoLuong * x.GiaBan })
                .GroupBy(x => x.HoTen)
                .Select(g => new
                {
                    KhachHang = g.Key,
                    TongMua = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.TongMua)
                .Take(10)
                .ToList();

            DG_BaoCao.ItemsSource = data;

            if (data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu khách hàng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Top 10 khách hàng mua nhiều nhất" };
            var col = new ColumnSeries { LabelFormatString = "{0:N0}" };
            var catAxis = new CategoryAxis { Position = AxisPosition.Bottom, Angle = 45 };
            var valAxis = new LinearAxis { Position = AxisPosition.Left, Title = "Tổng tiền" };

            foreach (var item in data)
            {
                col.Items.Add(new ColumnItem((double)item.TongMua));
                catAxis.Labels.Add(item.KhachHang);
            }

            model.Axes.Add(catAxis);
            model.Axes.Add(valAxis);
            model.Series.Add(col);

            PlotViewBaoCao.Model = model;
        }

        private void LoadNhaCungCap()
        {
            var data = db.NhapXuatKhoes
                .Where(nx => nx.LoaiNX == "Nhập" && nx.MaNCC != null)
                .Join(db.ChiTietNXes,
                      nx => nx.MaNX,
                      ct => ct.MaNX,
                      (nx, ct) => new { nx.MaNCC, ct.MaSP, ct.SoLuong })
                .Join(db.SanPhams,
                      t => t.MaSP,
                      sp => sp.MaSP,
                      (t, sp) => new { t.MaNCC, t.SoLuong, GiaNhap = sp.GiaNhap ?? 0m })
                .Join(db.NhaCungCaps,
                      x => x.MaNCC,
                      ncc => ncc.MaNCC,
                      (x, ncc) => new { ncc.TenNhaCC, ThanhTien = x.SoLuong * x.GiaNhap })
                .GroupBy(x => x.TenNhaCC)
                .Select(g => new
                {
                    NhaCungCap = g.Key,
                    TongNhap = g.Sum(x => x.ThanhTien)
                })
                .OrderByDescending(x => x.TongNhap)
                .Take(10)
                .ToList();

            DG_BaoCao.ItemsSource = data;

            if (data.Count == 0)
            {
                PlotViewBaoCao.Model = null;
                MessageBox.Show("Không có dữ liệu nhà cung cấp.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var model = new PlotModel { Title = "Top 10 nhà cung cấp theo giá trị nhập" };
            var col = new ColumnSeries { LabelFormatString = "{0:N0}" };
            var catAxis = new CategoryAxis { Position = AxisPosition.Bottom, Angle = 45 };
            var valAxis = new LinearAxis { Position = AxisPosition.Left, Title = "Tổng tiền" };

            foreach (var item in data)
            {
                col.Items.Add(new ColumnItem((double)item.TongNhap));
                catAxis.Labels.Add(item.NhaCungCap);
            }

            model.Axes.Add(catAxis);
            model.Axes.Add(valAxis);
            model.Series.Add(col);

            PlotViewBaoCao.Model = model;
        }


    }
}
