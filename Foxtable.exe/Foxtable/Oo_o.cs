using System;
using System.Net;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000203 RID: 515
	internal class Oo_o
	{
		// Token: 0x060019A7 RID: 6567 RVA: 0x000B74F4 File Offset: 0x000B56F4
		public Oo_o(PrintDoc A_0, HttpListenerResponse A_1)
		{
			this.oO0o0_oo.O0oo0. = A_0;
			this.oO0o0_oo.O0oo0. = A_1;
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x000B750C File Offset: 0x000B570C
		internal void <<EMPTY_NAME>>(object A_0)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(10) + ".pdf";
			string text2 = "";
			try
			{
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.oo___O0OO.0.()))
				{
					OO_00oOO.FileSys.CreateDirectory(O00O0_oo_.oo___O0OO.0.());
				}
				this.oO0o0_oo.O0oo0..SavePDF(text, false);
			}
			catch (Exception ex)
			{
				text2 = ex.Message;
			}
			if (OO_00oOO.FileSys.FileExists(text) && Operators.CompareString(text2, "", true) == 0)
			{
				new O0O0O_OO0o(text, this.oO0o0_oo.O0oo0.).o_0Oo0_oo.o0.(null);
				return;
			}
			new Oo_o0OOO_0O_(text2, this.oO0o0_oo.O0oo0., "utf-8").oO0o0_oo.O0oo0.(null);
		}

		// Token: 0x04000AA3 RID: 2723
		private PrintDoc <<EMPTY_NAME>>;

		// Token: 0x04000AA4 RID: 2724
		private HttpListenerResponse <<EMPTY_NAME>>;
	}
}
