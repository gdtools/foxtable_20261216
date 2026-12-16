using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004E0 RID: 1248
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0oo0O__o : List<Oo_O0_O_>
	{
		// Token: 0x060051B4 RID: 20916 RVA: 0x00246105 File Offset: 0x00244305
		public O0oo0O__o(List<Oo_O0_O_> A_0)
		{
			this.RedoInfos = A_0;
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x00246114 File Offset: 0x00244314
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

		// Token: 0x0400219B RID: 8603
		private List<Oo_O0_O_> RedoInfos;
	}
}
