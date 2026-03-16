using DigitalisNyomozas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digitalis_nyomozas;

public class Ugy
{
	private int azonosito;
	private string cim;
	private string leiras;
	private Ugy_Allapot allapot;
	private Szemelyek szemelyek;
	private Bizonyitek bizonyitek;

	public Ugy(int azonosito, string cim, string leiras, Ugy_Allapot allapot, Szemelyek szemelyek, Bizonyitek bizonyitek)
	{
		this.azonosito = azonosito;
		this.cim = cim;
		this.leiras = leiras;
		this.allapot = allapot;
		this.szemelyek = szemelyek;
		this.bizonyitek = bizonyitek;
	}


	public string Leiras
	{
		get => leiras;
		set => leiras = value;
	}

	public string Cim
	{
		get => cim;
		set => cim = value;
	}

	public int Azonosito
	{
		get => azonosito;
		set => azonosito = value;
	}

	public void Szemelyek()
	{
		foreach (var item in Ugy)
		{
			Console.WriteLine(item.szemelyek);
		}
	}

	public void Bizonyitek()
	{
		foreach (var item in Ugy)
		{
			Console.WriteLine(item.bizonyitek);
		}
	}
}
