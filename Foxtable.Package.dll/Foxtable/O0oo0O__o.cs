using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004CD RID: 1229
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0oo0O__o : List<Oo_O0_O_>
	{
		// Token: 0x06004ECA RID: 20170 RVA: 0x0020A87D File Offset: 0x00208A7D
		public O0oo0O__o(List<Oo_O0_O_> A_0)
		{
			this.RedoInfos = A_0;
		}

		// Token: 0x06004ECB RID: 20171 RVA: 0x0020A88C File Offset: 0x00208A8C
		public void <<EMPTY_NAME>>(Oo_O0_O_ A_0)
		{
			base.Add(A_0);
			if (this.RedoInfos.Count > 0 && A_0 != this.RedoInfos[this.RedoInfos.Count - 1])
			{
				this.RedoInfos.Clear();
			}
			if (base.Count > 100)
			{
				base.RemoveAt(0);
			}
		}

		// Token: 0x040020A9 RID: 8361
		private List<Oo_O0_O_> RedoInfos;
	}
}
