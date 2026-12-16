using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Foxtable
{
	// Token: 0x020001C7 RID: 455
	internal class OOO_0 : IMBuddy
	{
		// Token: 0x060015F3 RID: 5619 RVA: 0x000998EF File Offset: 0x00097AEF
		internal OOO_0(string A_0, IPEndPoint A_1, string A_2, string A_3) : base(A_0, A_1, A_2)
		{
			this.oo.___. = A_0;
			this.oO.OoO. = A_2;
			this.O.o00_o. = A_3;
			this.oo.___. = DateTime.Now;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0009991B File Offset: 0x00097B1B
		internal string <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00099923 File Offset: 0x00097B23
		public string <<EMPTY_NAME>>()
		{
			return this.oO.OoO.;
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0009992B File Offset: 0x00097B2B
		public List<IMBuddy> <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00099933 File Offset: 0x00097B33
		public void <<EMPTY_NAME>>(List<IMBuddy> A_0)
		{
			this.oo.___. = A_0;
			this.oO0O0o__.O0__. = true;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00099943 File Offset: 0x00097B43
		internal string <<EMPTY_NAME>>()
		{
			return this.O.o00_o.;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0009994C File Offset: 0x00097B4C
		internal string <<EMPTY_NAME>>()
		{
			if (this.oO0O0o__.O0__.)
			{
				this.oO0O0o__.O0__. = false;
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					foreach (IMBuddy imbuddy in this.oo.___.)
					{
						stringBuilder.Append(imbuddy.Name + ",");
					}
				}
				finally
				{
					List<IMBuddy>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (stringBuilder.Length > 0)
				{
					this.o0_O._o_0_0O0. = stringBuilder.ToString().Trim(new char[]
					{
						','
					});
				}
				else
				{
					this.o0_O._o_0_0O0. = "";
				}
			}
			return this.o0_O._o_0_0O0.;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00099A00 File Offset: 0x00097C00
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0_O._o_0_0O0. = A_0;
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00099A09 File Offset: 0x00097C09
		internal DateTime <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00099A11 File Offset: 0x00097C11
		internal void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.oo.___. = A_0;
		}

		// Token: 0x040008A0 RID: 2208
		private string <<EMPTY_NAME>>;

		// Token: 0x040008A1 RID: 2209
		private string <<EMPTY_NAME>>;

		// Token: 0x040008A2 RID: 2210
		private List<IMBuddy> <<EMPTY_NAME>>;

		// Token: 0x040008A3 RID: 2211
		private string <<EMPTY_NAME>>;

		// Token: 0x040008A4 RID: 2212
		private string <<EMPTY_NAME>>;

		// Token: 0x040008A5 RID: 2213
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008A6 RID: 2214
		private bool <<EMPTY_NAME>>;
	}
}
