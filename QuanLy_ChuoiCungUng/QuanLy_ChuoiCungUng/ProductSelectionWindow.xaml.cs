using System.Collections.Generic;
using System.Windows;

namespace QuanLy_ChuoiCungUng
{
    public partial class ProductSelectionWindow : Window
    {
        public SanPham SelectedProduct { get; private set; }

        public ProductSelectionWindow(List<SanPham> products)
        {
            InitializeComponent();
            DG_SP.ItemsSource = products;
        }

        private void Btn_Chon_Click(object sender, RoutedEventArgs e)
        {
            if (DG_SP.SelectedItem != null)
            {
                SelectedProduct = DG_SP.SelectedItem as SanPham;
                DialogResult = true;
            }
        }
    }
}
