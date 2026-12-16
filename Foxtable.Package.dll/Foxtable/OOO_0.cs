using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Foxtable
{
	// Token: 0x020001BA RID: 442
	internal class OOO_0 : IMBuddy
	{
		// Token: 0x060014A4 RID: 5284 RVA: 0x000814C7 File Offset: 0x0007F6C7
		internal OOO_0(string A_0, IPEndPoint A_1, string A_2, string A_3) : base(A_0, A_1, A_2)
		{
			this.oo.___. = A_0;
			this.oO.OoO. = A_2;
			this.O.o00_o. = A_3;
			this.oo.___. = DateTime.Now;
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x000814F3 File Offset: 0x0007F6F3
		internal string <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x000814FB File Offset: 0x0007F6FB
		public string <<EMPTY_NAME>>()
		{
			return this.oO.OoO.;
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x00081503 File Offset: 0x0007F703
		public List<IMBuddy> <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0008150B File Offset: 0x0007F70B
		public void <<EMPTY_NAME>>(List<IMBuddy> A_0)
		{
			this.oo.___. = A_0;
			this.oO0O0o__.O0__. = true;
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0008151B File Offset: 0x0007F71B
		internal string <<EMPTY_NAME>>()
		{
			return this.O.o00_o.;
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00081524 File Offset: 0x0007F724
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

		// Token: 0x060014AB RID: 5291 RVA: 0x000815D8 File Offset: 0x0007F7D8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0_O._o_0_0O0. = A_0;
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x000815E1 File Offset: 0x0007F7E1
		internal DateTime <<EMPTY_NAME>>()
		{
			return this.oo.___.;
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x000815E9 File Offset: 0x0007F7E9
		internal void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.oo.___. = A_0;
		}

		// Token: 0x04000813 RID: 2067
		private string <<EMPTY_NAME>>;

		// Token: 0x04000814 RID: 2068
		private string <<EMPTY_NAME>>;

		// Token: 0x04000815 RID: 2069
		private List<IMBuddy> <<EMPTY_NAME>>;

		// Token: 0x04000816 RID: 2070
		private string <<EMPTY_NAME>>;

		// Token: 0x04000817 RID: 2071
		private string <<EMPTY_NAME>>;

		// Token: 0x04000818 RID: 2072
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000819 RID: 2073
		private bool <<EMPTY_NAME>>;
	}
}
