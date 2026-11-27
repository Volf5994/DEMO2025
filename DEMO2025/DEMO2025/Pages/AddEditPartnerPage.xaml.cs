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
	/// Логика взаимодействия для AddEditPartnerPage.xaml
	/// </summary>
	public partial class AddEditPartnerPage : Page
	{
		Partner context;
		public AddEditPartnerPage(Partner partner)
		{
			InitializeComponent();
			context = partner;
			DataContext = context;
			CBTypePartner.ItemsSource = App.db.TypePartner.ToList();
		}

		private void BTSave_Click(object sender, RoutedEventArgs e)
		{
			string error = "";
			if (!string.IsNullOrWhiteSpace(TBName.Text))
				error += "Поле название пустое!\n";
			if (CBTypePartner.SelectedValue == null)
				error = "Не выбрали тип партнера";
			if (!string.IsNullOrWhiteSpace(TBDirector.Text))
				error += "Поле ФИО директора пустое!\n";
			if (!string.IsNullOrWhiteSpace(TBRaiting.Text))
				error += "Поле рейтинга пустое!\n";
			if (!string.IsNullOrWhiteSpace(TBEmail.Text))
				error += "Поле почта пустое!\n";
			if (!string.IsNullOrWhiteSpace(TBPhone.Text))
				error += "Поле номер телефона пустое!\n";
			if (!string.IsNullOrWhiteSpace(TBAdress.Text))
				error += "Поле адресс пустое!\n";

			if (context.id == 0)
				App.db.Partner.Add(context);

			App.db.SaveChanges();
			NavigationService.GoBack();
		}

		private void BTBack_Click(object sender, RoutedEventArgs e)
		{
			NavigationService.GoBack();
		}
	}
}
