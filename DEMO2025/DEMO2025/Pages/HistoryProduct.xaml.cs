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
using DEMO2025.Models;

namespace DEMO2025.Pages
{
	/// <summary>
	/// Логика взаимодействия для HistoryProduct.xaml
	/// </summary>
	public partial class HistoryProduct : Page
	{
		public HistoryProduct(Partner partner)
		{
			InitializeComponent();
			DGHisProduct.ItemsSource = App.db.ProductPartner.Where(x=>x.PartnerId == partner.id).ToList();
		}

		private void BTBack_Click(object sender, RoutedEventArgs e)
		{
			NavigationService.GoBack();
        }
    }
}
