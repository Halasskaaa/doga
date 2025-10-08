using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace doga
{
	internal class Dolgozok
	{
		private string name;
		private string beosztas;
		private string email;
		private string telefonszam;
		private int fizetes;
		private string nem;

		public Dolgozok(string name, string beosztas, string email, string telefonszam, int fizetes, string nem)
		{
			this.name = name;
			this.beosztas = beosztas;
			this.email = email;
			this.telefonszam = telefonszam;
			this.fizetes = fizetes;
			this.nem = nem;
		}

		public string Name { get => name; set => name = value; }
		public string Beosztas { get => beosztas; set => beosztas = value; }
		public string Email { get => email; set => email = value; }
		public string Telefonszam { get => telefonszam; set => telefonszam = value; }
		public int Fizetes { get => fizetes; set => fizetes = value; }
		public string Nem { get => nem; set => nem = value; }


	}
}
