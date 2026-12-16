using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000431 RID: 1073
	internal class OOO00o_ : O0O0_O__0Ooo
	{
		// Token: 0x060048D0 RID: 18640 RVA: 0x001F587E File Offset: 0x001F3A7E
		internal OOO00o_(TreeNode A_0, ControlHolder A_1)
		{
			this.O_.O___0O_Oo. = A_0;
			this.O.O_. = A_0.Parent;
			this.O_.O___0O_Oo. = A_0.TreeView;
			this.O_.O___0O_Oo. = A_1;
			this.O_.O___0O_Oo. = A_0.Index;
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x001F58B8 File Offset: 0x001F3AB8
		internal void <<EMPTY_NAME>>()
		{
			if (this.O.O_. == null)
			{
				this.O_.O___0O_Oo..Nodes.Insert(this.O_.O___0O_Oo., this.O_.O___0O_Oo.);
			}
			else
			{
				this.O.O_..Nodes.Insert(this.O_.O___0O_Oo., this.O_.O___0O_Oo.);
			}
			this.O_.O___0O_Oo..SelectedNode = this.O_.O___0O_Oo.;
			if (!this.O_.O___0O_Oo..Selected)
			{
				this.O_.O___0O_Oo..Selected = true;
			}
		}

		// Token: 0x04001D64 RID: 7524
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001D65 RID: 7525
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001D66 RID: 7526
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04001D67 RID: 7527
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D68 RID: 7528
		private ControlHolder <<EMPTY_NAME>>;
	}
}
