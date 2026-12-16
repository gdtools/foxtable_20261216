using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200042B RID: 1067
	internal class oOo_oOoO_oO_0 : O0O0_O__0Ooo
	{
		// Token: 0x06004638 RID: 17976 RVA: 0x001C6124 File Offset: 0x001C4324
		internal oOo_oOoO_oO_0(TreeNode A_0, ControlHolder A_1)
		{
			this.o.0_O_oO_O0O_. = A_0;
			this.o.0_O_oO_O0O_. = A_0.Text;
			this.o.0_O_oO_O0O_. = A_1;
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x001C6148 File Offset: 0x001C4348
		internal void <<EMPTY_NAME>>()
		{
			this.o.0_O_oO_O0O_..Text = this.o.0_O_oO_O0O_.;
			this.o.0_O_oO_O0O_..TreeView.SelectedNode = this.o.0_O_oO_O0O_.;
			if (!this.o.0_O_oO_O0O_..Selected)
			{
				this.o.0_O_oO_O0O_..Selected = true;
			}
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x001C6195 File Offset: 0x001C4395
		internal string <<EMPTY_NAME>>()
		{
			return this.o.0_O_oO_O0O_.;
		}

		// Token: 0x04001CAB RID: 7339
		private TreeNode <<EMPTY_NAME>>;

		// Token: 0x04001CAC RID: 7340
		private ControlHolder <<EMPTY_NAME>>;

		// Token: 0x04001CAD RID: 7341
		private string <<EMPTY_NAME>>;
	}
}
