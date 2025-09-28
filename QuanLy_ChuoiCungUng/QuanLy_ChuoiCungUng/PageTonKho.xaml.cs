using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLy_ChuoiCungUng
{
    public partial class PageTonKho : Page
    {
        private readonly QL_SCMEntities db = new QL_SCMEntities();

        public PageTonKho()
        {
            InitializeComponent();
            LoadKho();
            LoadData();
        }

        // Load danh sách kho vào combobox
        private void LoadKho()
        {
            cb_Kho.ItemsSource = db.Khoes.ToList();
            cb_Kho.DisplayMemberPath = "TenKho";
            cb_Kho.SelectedValuePath = "MaKho";
        }

        // Load toàn bộ dữ liệu tồn kho
        private void LoadData()
        {
            var query = from tk in db.TonKhoes
                        join sp in db.SanPhams on tk.MaSP equals sp.MaSP
                        join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC
                        join k in db.Khoes on tk.MaKho equals k.MaKho
                        where tk.SoLuong > 0 // chỉ lấy sản phẩm còn >0
                        select new
                        {
                            sp.MaSP,
                            sp.TenSP,
                            TenNCC = ncc.TenNhaCC,
                            tk.MaKho,
                            TenKho = k.TenKho,
                            SoLuong = tk.SoLuong ?? 0,
                            NgayCapNhat = tk.NgayCapNhat ?? DateTime.Now
                        };

            DG_DSSP.ItemsSource = query.ToList();
        }


        // Lọc dữ liệu
        private void FilterData()
        {
            var query = from sp in db.SanPhams
                        join tk in db.TonKhoes on sp.MaSP equals tk.MaSP
                        join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC
                        join k in db.Khoes on tk.MaKho equals k.MaKho
                        where tk.SoLuong > 0 // lọc luôn số lượng > 0
                        select new
                        {
                            sp.MaSP,
                            sp.TenSP,
                            TenNCC = ncc.TenNhaCC,
                            tk.MaKho,
                            TenKho = k.TenKho,
                            SoLuong = tk.SoLuong ?? 0,
                            NgayCapNhat = tk.NgayCapNhat ?? DateTime.Now
                        };

            // lọc theo kho
            if (cb_Kho.SelectedValue != null)
            {
                string maKho = cb_Kho.SelectedValue.ToString();
                query = query.Where(x => x.MaKho == maKho);
            }

            // lọc theo tình trạng số lượng
            if (cb_LocSP.SelectedItem is ComboBoxItem selected)
            {
                switch (selected.Content.ToString())
                {
                    case "Sắp hết":
                        query = query.Where(x => x.SoLuong < 10);
                        break;
                    case "Còn nhiều":
                        query = query.Where(x => x.SoLuong > 100);
                        break;
                    case "Tất cả":
                        break;
                }
            }

            DG_DSSP.ItemsSource = query.ToList();
        }


        private void cb_Kho_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterData();
        }

        private void cb_LocSP_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterData();
        }

        // Mở cửa sổ chi tiết sản phẩm khi double click
        // Mở cửa sổ chi tiết sản phẩm khi double click
        private void DG_DSSP_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = DG_DSSP.SelectedItem;
            if (selectedItem != null)
            {
                dynamic sp = selectedItem;

                // Truyền trực tiếp vào constructor
                ProductDetailWindow detail = new ProductDetailWindow(
                    sp.MaSP,
                    sp.TenSP,
                    sp.TenNCC,
                    sp.TenKho,
                    sp.SoLuong,
                    sp.NgayCapNhat
                );

                detail.ShowDialog();
            }
        }

    }
}
