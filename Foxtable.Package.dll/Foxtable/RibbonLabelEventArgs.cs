using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A6 RID: 1190
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonLabelEventArgs
	{
		// Token: 0x06004DA7 RID: 19879 RVA: 0x00202A2B File Offset: 0x00200C2B
		public RibbonLabelEventArgs(Label A_0)
		{
			this.o_._0o0O__0000. = A_0;
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06004DA8 RID: 19880 RVA: 0x00202A3A File Offset: 0x00200C3A
		public Label Label
		{
			get
			{
				return this.o_._0o0O__0000.;
			}
		}

		// Token: 0x04002020 RID: 8224
		private Label <<EMPTY_NAME>>;
	}
}
