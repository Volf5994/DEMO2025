using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEMO2025.Models.Calculate
{
	public class CalculateProduct
	{
		public int KolProduct(int TypeProductId, int TypeMaterialId, int Amount, decimal Width, decimal Hieght)
		{
			if (Amount < 0 || Width < 0 || Hieght < 0)
				return -1;
			var materialType = App.db.MaterialType.FirstOrDefault(x => x.id == TypeMaterialId);
			var productType = App.db.TypeProduct.FirstOrDefault(x => x.id == TypeProductId);

			if (materialType == null || productType == null)
				return -1;

			decimal KoafProduct = productType.KoafProductType;
			decimal PercentBrack = materialType.PercentBrack;

			decimal EdProduct = Width * Hieght * KoafProduct;
			PercentBrack = EdProduct * PercentBrack;
			decimal Res = (PercentBrack + EdProduct) * Amount;

			return (int)Math.Ceiling(Res);
		}
	}
}
