using DinamoPlus.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using DinamoPlus.Models;

namespace DinamoPlus.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Hesapla()
		{
			var anaTarih = new DateTime(2020, 5, 23);

			var tablo1 = new List<Kayit>
			{
				new Kayit { KayitNo = 1, Baslangic = anaTarih.Add(new TimeSpan(7, 30, 0)), Bitis = anaTarih.Add(new TimeSpan(8, 30, 0)), Statu = "URETIM" },
				new Kayit { KayitNo = 2, Baslangic = anaTarih.Add(new TimeSpan(8, 30, 0)), Bitis = anaTarih.Add(new TimeSpan(12, 0, 0)), Statu = "URETIM" },
				new Kayit { KayitNo = 3, Baslangic = anaTarih.Add(new TimeSpan(12, 0, 0)), Bitis = anaTarih.Add(new TimeSpan(13, 0, 0)), Statu = "URETIM" },
				new Kayit { KayitNo = 4, Baslangic = anaTarih.Add(new TimeSpan(13, 0, 0)), Bitis = anaTarih.Add(new TimeSpan(13, 45, 0)), Statu = "DURUÞ", DurusNedeni = "ARIZA" },
				new Kayit { KayitNo = 5, Baslangic = anaTarih.Add(new TimeSpan(13, 45, 0)), Bitis = anaTarih.Add(new TimeSpan(17, 30, 0)), Statu = "URETIM" }
			};

			var tablo2 = new List<StandartDurus>
			{
				new StandartDurus { Baslangic = new TimeSpan(10, 0, 0), Bitis = new TimeSpan(10, 15, 0), Neden = "Çay Molasý" },
				new StandartDurus { Baslangic = new TimeSpan(12, 0, 0), Bitis = new TimeSpan(12, 30, 0), Neden = "Yemek Molasý" },
				new StandartDurus { Baslangic = new TimeSpan(15, 0, 0), Bitis = new TimeSpan(15, 15, 0), Neden = "Çay Molasý" }
			};

			var tablo3 = new List<Kayit>();

			foreach (var islem in tablo1)
			{
				if (islem.Statu == "DURUÞ")
				{
					tablo3.Add(islem);
					continue;
				}

				var islemBaslangic = islem.Baslangic;
				var islemBitis = islem.Bitis;

				var arayaGirenMolalar = tablo2
					.Where(m => anaTarih.Add(m.Bitis) > islemBaslangic && anaTarih.Add(m.Baslangic) < islemBitis)
					.OrderBy(m => m.Baslangic)
					.ToList();

				var anlikZaman = islemBaslangic;

				foreach (var mola in arayaGirenMolalar)
				{
					var molaBaslangic = anaTarih.Add(mola.Baslangic);
					var molaBitis = anaTarih.Add(mola.Bitis);

					if (anlikZaman < molaBaslangic)
					{
						tablo3.Add(new Kayit { KayitNo = islem.KayitNo, Baslangic = anlikZaman, Bitis = molaBaslangic, Statu = "URETIM" });
					}

					var gecerliMolaBaslangic = molaBaslangic > anlikZaman ? molaBaslangic : anlikZaman;
					var gecerliMolaBitis = molaBitis < islemBitis ? molaBitis : islemBitis;

					tablo3.Add(new Kayit { KayitNo = islem.KayitNo, Baslangic = gecerliMolaBaslangic, Bitis = gecerliMolaBitis, Statu = "DURUÞ", DurusNedeni = mola.Neden });

					anlikZaman = gecerliMolaBitis;
				}

				if (anlikZaman < islemBitis)
				{
					tablo3.Add(new Kayit { KayitNo = islem.KayitNo, Baslangic = anlikZaman, Bitis = islemBitis, Statu = "URETIM" });
				}
			}

			return View("Sonuc", tablo3);
		}
	}
}
