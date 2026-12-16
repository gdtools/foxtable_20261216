using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200043D RID: 1085
	internal class o_Oooo_0___0 : O0O0_O__0Ooo
	{
		// Token: 0x060048EC RID: 18668 RVA: 0x001F5F6A File Offset: 0x001F416A
		internal o_Oooo_0___0(TreeNode A_0, ControlHolder A_1)
		{
			this.Node = A_0;
			this.Holder = A_1;
			this.Index = A_0.Index;
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x001F5F8C File Offset: 0x001F418C
		internal void Undo()
		{
			TreeNodeCollection nodes;
			if (this.Node.Parent == null)
			{
				nodes = this.Node.TreeView.Nodes;
			}
			else
			{
				nodes = this.Node.Parent.Nodes;
			}
			nodes.Remove(this.Node);
			nodes.Insert(this.Index, this.Node);
			this.Node.TreeView.SelectedNode = this.Node;
			if (!this.Holder.Selected)
			{
				this.Holder.Selected = true;
			}
		}

		// Token: 0x04001D87 RID: 7559
		private TreeNode Node;

		// Token: 0x04001D88 RID: 7560
		private ControlHolder Holder;

		// Token: 0x04001D89 RID: 7561
		private int Index;
	}
}
