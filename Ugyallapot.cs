using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalisNyomozas
{
	internal class Ugyallapot
	{
		private string aktualisStatusz;
		private string feladat;

		public Ugyallapot(string aktualisStatusz, string feladat)
		{
			this.aktualisStatusz = aktualisStatusz;
			this.feladat = feladat;
		}

		public string AktualisStatusz { get => aktualisStatusz; set => aktualisStatusz = value; }
		public string Feladat { get => feladat; set => feladat = value; }

		public override string ToString()
		{
			if (feladat != "")
			{
				return $"Az ügyállapota: {this.aktualisStatusz}, hozzá tartozó feladat: {this.feladat}";
			}
			else 
			{
				return $"Az ügyállapota: {this.aktualisStatusz}";
			}
			
		}

	}
}
