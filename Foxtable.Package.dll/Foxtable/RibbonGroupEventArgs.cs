using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AA RID: 1194
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonGroupEventArgs
	{
		// Token: 0x06004DAF RID: 19887 RVA: 0x00202A87 File Offset: 0x00200C87
		public RibbonGroupEventArgs(Group A_0)
		{
			this.o0OO_O.oO_o. = A_0;
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06004DB0 RID: 19888 RVA: 0x00202A96 File Offset: 0x00200C96
		public Group Group
		{
			get
			{
				return this.o0OO_O.oO_o.;
			}
		}

		// Token: 0x04002024 RID: 8228
		private Group <<EMPTY_NAME>>;
	}
}
