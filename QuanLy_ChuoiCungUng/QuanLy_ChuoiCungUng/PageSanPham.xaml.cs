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
using Microsoft.Win32;
using System.IO;

namespace QuanLy_ChuoiCungUng
{
    /// <summary>
    /// Interaction logic for PageSanPham.xaml
    /// </summary>
    public partial class PageSanPham : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();
        string imagePath = null; // lưu đường dẫn ảnh

        public PageSanPham()
        {
            InitializeComponent();
            LoadData();
            LoadNCC();
        }

        // Load dữ liệu vào DataGrid
        private void LoadData()
        {
            var query = from sp in db.SanPhams
                        join ncc in db.NhaCungCaps on sp.MaNCC equals ncc.MaNCC
                        select new
                        {
                            sp.MaSP,
                            sp.TenSP,
                            sp.MaNCC,
                            TenNCC = ncc.TenNhaCC,
                            sp.GiaNhap,
                            sp.GiaBan,
                            sp.DonVi,
                            sp.HinhAnh
                        };

            DG_SP.ItemsSource = query.ToList();
        }

        // Load nhà cung cấp
        private void LoadNCC()
        {
            cb_NCC.ItemsSource = db.NhaCungCaps.ToList();
            cb_NCC.DisplayMemberPath = "TenNhaCC"; // Hiển thị tên
            cb_NCC.SelectedValuePath = "MaNCC";    // Giá trị thực sự
        }

        // Chọn ảnh
        private void Btn_Anh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (open.ShowDialog() == true)
            {
                imagePath = open.FileName;
                img_SanPham.Source = new BitmapImage(new Uri(imagePath));
            }
        }

        // Thêm sản phẩm
        private void Btn_Them_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SanPham sp = new SanPham
                {
                    MaSP = txt_MaSP.Text,
                    TenSP = txt_TenSP.Text,
                    MaNCC = cb_NCC.SelectedValue?.ToString(),
                    GiaNhap = decimal.Parse(txt_GiaNhap.Text),
                    GiaBan = decimal.Parse(txt_GiaBan.Text),
                    DonVi = txt_DonVi.Text,
                    HinhAnh = imagePath
                };

                db.SanPhams.Add(sp);
                db.SaveChanges();
                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message);
            }
        }

        // Sửa sản phẩm
        private void Btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string maSP = txt_MaSP.Text;
                var sp = db.SanPhams.FirstOrDefault(x => x.MaSP == maSP);
                if (sp != null)
                {
                    sp.TenSP = txt_TenSP.Text;
                    sp.MaNCC = cb_NCC.SelectedValue?.ToString();
                    sp.GiaNhap = decimal.Parse(txt_GiaNhap.Text);
                    sp.GiaBan = decimal.Parse(txt_GiaBan.Text);
                    sp.DonVi = txt_DonVi.Text;
                    if (imagePath != null) sp.HinhAnh = imagePath;

                    db.SaveChanges();
                    MessageBox.Show("Sửa sản phẩm thành công!");
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sản phẩm: " + ex.Message);
            }
        }

        // Xóa sản phẩm
        private void Btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string maSP = txt_MaSP.Text;
                var sp = db.SanPhams.FirstOrDefault(x => x.MaSP == maSP);
                if (sp != null)
                {
                    db.SanPhams.Remove(sp);
                    db.SaveChanges();
                    MessageBox.Show("Xóa sản phẩm thành công!");
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message);
            }
        }

        // Chọn dòng trong DataGrid để load lên form
        private void DG_SP_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DG_SP.SelectedItem != null)
            {
                dynamic row = DG_SP.SelectedItem;
                txt_MaSP.Text = row.MaSP;
                txt_TenSP.Text = row.TenSP;
                cb_NCC.SelectedValue = row.MaNCC; // chọn NCC trong combobox
                txt_GiaNhap.Text = row.GiaNhap.ToString();
                txt_GiaBan.Text = row.GiaBan.ToString();
                txt_DonVi.Text = row.DonVi;
                imagePath = row.HinhAnh;

                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    img_SanPham.Source = new BitmapImage(new Uri(imagePath));
                }
                else
                {
                    img_SanPham.Source = null;
                }
            }
        }

        // Reset form
        private void ClearForm()
        {
            txt_MaSP.Clear();
            txt_TenSP.Clear();
            cb_NCC.SelectedIndex = -1;
            txt_GiaNhap.Clear();
            txt_GiaBan.Clear();
            txt_DonVi.Clear();
            img_SanPham.Source = null;
            imagePath = null;
        }
    }
}
