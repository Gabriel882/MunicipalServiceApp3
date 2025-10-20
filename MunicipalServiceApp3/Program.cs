using MunicipalServiceApp3;
using System;
using System.Windows.Forms;

namespace MunicipalServiceApplication3
{
	static class Program
	{
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
