using System;
using System.Windows.Forms;

namespace OpenProtocolTester
{
	// Token: 0x02000052 RID: 82
	internal static class Program
	{
		// Token: 0x0600025D RID: 605 RVA: 0x0000B928 File Offset: 0x00009B28
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
