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
	/// Логика взаимодействия для PartnerPage.xaml
	/// </summary>
	public partial class PartnerPage : Page
	{
		public PartnerPage()
		{
			InitializeComponent();
			
		}

		private void Page_Loaded(object sender, RoutedEventArgs e)
		{
			LVPartner.ItemsSource = App.db.Partner.ToList();
		}

		private void LVPartner_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			var select = LVPartner.SelectedValue as Partner;

			if (select != null)
				NavigationService.Navigate(new AddEditPartnerPage(select));
		}

		private void BTAdd_Click(object sender, RoutedEventArgs e)
		{
			NavigationService.Navigate(new AddEditPartnerPage(new Partner()));
		}

		private void BTHisProduct_Click(object sender, RoutedEventArgs e)
		{
			var select = LVPartner.SelectedValue as Partner;

			if (select != null)
				NavigationService.Navigate(new HistoryProduct(select));

			else
				MessageBox.Show("Вы не выбрали партнера");
		}
	}
}
