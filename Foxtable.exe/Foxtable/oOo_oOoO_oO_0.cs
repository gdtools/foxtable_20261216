using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200043B RID: 1083
	internal class oOo_oOoO_oO_0 : O0O0_O__0Ooo
	{
		// Token: 0x060048E7 RID: 18663 RVA: 0x001F5E10 File Offset: 0x001F4010
		internal oOo_oOoO_oO_0(TreeNode A_0, ControlHolder A_1)
		{
			this.o.0_O_oO_O0O_. = A_0;
			this.o.0_O_oO_O0O_. = A_0.Text;
			this.o.0_O_oO_O0O_. = A_1;
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x001F5E34 File Offset: 0x001F4034
		internal void <<EMPTY_NAME>>()
		{
			this.o.0_O_oO_O0O_..Text = this.o.0_O_oO_O0O_.;
			this.o.0_O_oO_O0O_..TreeView.SelectedNode = this.o.0_O_oO_O0O_.;
			if (!this.o.0_O_oO_O0O_..Selected)
			{
				this.o.0_O_oO_O0O_..Selected = true;
			}
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x001F5E81 File Offset: 0x001F4081
		internal string <<EMPTY_NAME>>()
		{
			return this.o.0_O_oO_O0O_.;
		}

		// Token: 0x04001D80 RID: 7552
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001D81 RID: 7553
		private ControlHolder <<EMPTY_NAME>>;

		// Token: 0x04001D82 RID: 7554
		private string <<EMPTY_NAME>>;
	}
}
