using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200042C RID: 1068
	internal class OooOoO_o0_Ooo : O0O0_O__0Ooo
	{
		// Token: 0x0600463B RID: 17979 RVA: 0x001C61A0 File Offset: 0x001C43A0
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

		// Token: 0x0600463C RID: 17980 RVA: 0x001C61FC File Offset: 0x001C43FC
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

		// Token: 0x04001CAE RID: 7342
		private TreeNode Node;

		// Token: 0x04001CAF RID: 7343
		private ControlHolder Holder;

		// Token: 0x04001CB0 RID: 7344
		private TreeNodeCollection ParentNodes;

		// Token: 0x04001CB1 RID: 7345
		private int Index;
	}
}
