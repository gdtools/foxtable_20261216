using System;
using System.Net;
using Foxtable.XLS;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001FF RID: 511
	internal class O__O00o00_
	{
		// Token: 0x0600199F RID: 6559 RVA: 0x000B6DCC File Offset: 0x000B4FCC
		internal O__O00o00_(HttpListenerResponse A_0, Book A_1)
		{
			this.oO_o0000O.O_0o. = true;
			this.oO_o0000O.O_0o. = A_0;
			this.oO_o0000O.O_0o. = A_1;
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x000B6DEC File Offset: 0x000B4FEC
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
				if (this.oO_o0000O.O_0o.)
				{
					if (this.oO_o0000O.O_0o. == null || this.oO_o0000O.O_0o..Length == 0)
					{
						this.oO_o0000O.O_0o..Build(new int[0]);
					}
					else
					{
						this.oO_o0000O.O_0o..Build(this.oO_o0000O.O_0o.);
					}
				}
				this.oO_o0000O.O_0o..SaveToPdf(text);
			}
			catch (Exception ex)
			{
				text2 = ex.Message;
			}
			if (OO_00oOO.FileSys.FileExists(text) && Operators.CompareString(text2, "", true) == 0)
			{
				new O0O0O_OO0o(text, this.oO_o0000O.O_0o.).o_0Oo0_oo.o0.(null);
				return;
			}
			new Oo_o0OOO_0O_(text2, this.oO_o0000O.O_0o., "utf-8").oO0o0_oo.O0oo0.(null);
		}

		// Token: 0x04000A90 RID: 2704
		private Book <<EMPTY_NAME>>;

		// Token: 0x04000A91 RID: 2705
		private HttpListenerResponse <<EMPTY_NAME>>;

		// Token: 0x04000A92 RID: 2706
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000A93 RID: 2707
		internal int[] <<EMPTY_NAME>>;
	}
}
