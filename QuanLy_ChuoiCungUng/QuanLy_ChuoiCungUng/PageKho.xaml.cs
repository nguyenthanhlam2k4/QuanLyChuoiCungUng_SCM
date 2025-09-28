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
    /// Interaction logic for PageKho.xaml
    /// </summary>
    public partial class PageKho : Page
    {
        QL_SCMEntities db = new QL_SCMEntities();

        public PageKho()
        {
            InitializeComponent();
            LoadKho();
            cb_TieuChi.ItemsSource = new List<string> { "Mã kho", "Tên kho", "Địa chỉ", "Người quản lý" };
            cb_TieuChi.SelectedIndex = 0;
        }

        void LoadKho()
        {
            DG_Kho.ItemsSource = db.Khoes.ToList();
        }

        private void Btn_Them_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var kho = new Kho
                {
                    MaKho = txt_Makho.Text,
                    TenKho = txt_TenKho.Text,
                    DiaChi = txt_DiaChi.Text,
                    NguoiQuanLy = txt_NguoiQuanLy.Text,
                    DienThoai = txt_DienThoaiKho.Text
                };

                db.Khoes.Add(kho);
                db.SaveChanges();
                LoadKho();

                MessageBox.Show("Thêm kho thành công!");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm kho: " + ex.Message);
            }
        }

        private void Btn_Sua_Click(object sender, RoutedEventArgs e)
        {
            var selected = DG_Kho.SelectedItem as Kho;
            if (selected != null)
            {
                selected.TenKho = txt_TenKho.Text;
                selected.DiaChi = txt_DiaChi.Text;
                selected.NguoiQuanLy = txt_NguoiQuanLy.Text;
                selected.DienThoai = txt_DienThoaiKho.Text;
                db.SaveChanges();
                LoadKho();
            }
        }

        private void Btn_Xoa_Click(object sender, RoutedEventArgs e)
        {
            var selected = DG_Kho.SelectedItem as Kho;
            if (selected != null)
            {
                db.Khoes.Remove(selected);
                db.SaveChanges();
                LoadKho();
            }
        }

        private void Btn_TimKiem_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txt_TimKiem.Text.ToLower();
            switch (cb_TieuChi.SelectedItem.ToString())
            {
                case "Mã kho":
                    DG_Kho.ItemsSource = db.Khoes.Where(k => k.MaKho.ToLower().Contains(keyword)).ToList();
                    break;
                case "Tên kho":
                    DG_Kho.ItemsSource = db.Khoes.Where(k => k.TenKho.ToLower().Contains(keyword)).ToList();
                    break;
                case "Địa chỉ":
                    DG_Kho.ItemsSource = db.Khoes.Where(k => k.DiaChi.ToLower().Contains(keyword)).ToList();
                    break;
                case "Người quản lý":
                    DG_Kho.ItemsSource = db.Khoes.Where(k => k.NguoiQuanLy.ToLower().Contains(keyword)).ToList();
                    break;
            }
        }
        private void ClearForm()
        {
            txt_Makho.Clear();
            txt_TenKho.Clear();
            txt_DiaChi.Clear();
            txt_NguoiQuanLy.Clear();
            txt_DienThoaiKho.Clear();
        }

        private void DG_Kho_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = DG_Kho.SelectedItem as Kho;
            if (selected != null)
            {
                txt_Makho.Text = selected.MaKho;
                txt_TenKho.Text = selected.TenKho;
                txt_DiaChi.Text = selected.DiaChi;
                txt_NguoiQuanLy.Text = selected.NguoiQuanLy;
                txt_DienThoaiKho.Text = selected.DienThoai;
            }
        }


        private void Btn_TaiLai_Click(object sender, RoutedEventArgs e)
        {
            LoadKho();
            txt_TimKiem.Clear();
            cb_TieuChi.SelectedIndex = 0;
        }
    }

}
