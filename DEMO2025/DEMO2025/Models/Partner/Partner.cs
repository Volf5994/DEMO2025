using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO2025.Models
{
	public partial class Partner
	{
		public int Discount
		{
			get
			{
				int totalAmount = 0;

				if (ProductPartner != null)
				{
					totalAmount = ProductPartner.Sum(x => (int)x.Amount);

					if (totalAmount > 300000) return 15;
					if (totalAmount > 50000) return 10;
					if (totalAmount > 10000) return 5;

					return 0;
				}

				return 0;
			}
		}
	}
}
