using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000421 RID: 1057
	internal class OOO00o_ : O0O0_O__0Ooo
	{
		// Token: 0x06004621 RID: 17953 RVA: 0x001C5B92 File Offset: 0x001C3D92
		internal OOO00o_(TreeNode A_0, ControlHolder A_1)
		{
			this.O_.O___0O_Oo. = A_0;
			this.O.O_. = A_0.Parent;
			this.O_.O___0O_Oo. = A_0.TreeView;
			this.O_.O___0O_Oo. = A_1;
			this.O_.O___0O_Oo. = A_0.Index;
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x001C5BCC File Offset: 0x001C3DCC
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

		// Token: 0x04001C8F RID: 7311
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001C90 RID: 7312
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001C91 RID: 7313
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04001C92 RID: 7314
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C93 RID: 7315
		private ControlHolder <<EMPTY_NAME>>;
	}
}
