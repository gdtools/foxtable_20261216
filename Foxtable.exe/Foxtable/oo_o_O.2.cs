using System;
using System.Net;
using Foxtable.XLS;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001FE RID: 510
	internal class oo_o_O
	{
		// Token: 0x0600199D RID: 6557 RVA: 0x000B6CAA File Offset: 0x000B4EAA
		internal oo_o_O(HttpListenerResponse A_0, Book A_1)
		{
			this.oO._o_O_. = true;
			this.oO_o0000O.O_0o. = A_0;
			this.oO._o_O_. = A_1;
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x000B6CC8 File Offset: 0x000B4EC8
		internal void <<EMPTY_NAME>>(object A_0)
		{
			string text = O00O0_oo_.oo___O0OO.0.() + o00O_O.oo0.0o0_0.(10) + ".htm";
			string text2 = "";
			try
			{
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.oo___O0OO.0.()))
				{
					OO_00oOO.FileSys.CreateDirectory(O00O0_oo_.oo___O0OO.0.());
				}
				if (this.oO._o_O_.)
				{
					if (this.oO._o_O_. == null || this.oO._o_O_..Length == 0)
					{
						this.oO._o_O_..Build(new int[0]);
					}
					else
					{
						this.oO._o_O_..Build(this.oO._o_O_.);
					}
				}
				this.oO._o_O_..SaveToHTML(text);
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

		// Token: 0x04000A8C RID: 2700
		private Book <<EMPTY_NAME>>;

		// Token: 0x04000A8D RID: 2701
		private HttpListenerResponse <<EMPTY_NAME>>;

		// Token: 0x04000A8E RID: 2702
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000A8F RID: 2703
		internal int[] <<EMPTY_NAME>>;
	}
}
