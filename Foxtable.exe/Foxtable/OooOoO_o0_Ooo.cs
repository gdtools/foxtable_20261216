using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200043C RID: 1084
	internal class OooOoO_o0_Ooo : O0O0_O__0Ooo
	{
		// Token: 0x060048EA RID: 18666 RVA: 0x001F5E8C File Offset: 0x001F408C
		internal OooOoO_o0_Ooo(TreeNode A_0, ControlHolder A_1)
		{
			this.Node = A_0;
			this.Holder = A_1;
			if (A_0.Parent == null)
			{
				this.ParentNodes = A_0.TreeView.Nodes;
			}
			else
			{
				this.ParentNodes = A_0.Parent.Nodes;
			}
			this.Index = A_0.Index;
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x001F5EE8 File Offset: 0x001F40E8
		internal void Undo()
		{
			if (this.Node.Parent == null)
			{
				this.Node.TreeView.Nodes.Remove(this.Node);
			}
			else
			{
				this.Node.Parent.Nodes.Remove(this.Node);
			}
			this.ParentNodes.Insert(this.Index, this.Node);
			if (!this.Holder.Selected)
			{
				this.Holder.Selected = true;
			}
		}

		// Token: 0x04001D83 RID: 7555
		private TreeNode Node;

		// Token: 0x04001D84 RID: 7556
		private ControlHolder Holder;

		// Token: 0x04001D85 RID: 7557
		private TreeNodeCollection ParentNodes;

		// Token: 0x04001D86 RID: 7558
		private int Index;
	}
}
