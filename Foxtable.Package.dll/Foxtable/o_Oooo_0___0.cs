using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200042D RID: 1069
	internal class o_Oooo_0___0 : O0O0_O__0Ooo
	{
		// Token: 0x0600463D RID: 17981 RVA: 0x001C627E File Offset: 0x001C447E
		internal o_Oooo_0___0(TreeNode A_0, ControlHolder A_1)
		{
			this.Node = A_0;
			this.Holder = A_1;
			this.Index = A_0.Index;
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x001C62A0 File Offset: 0x001C44A0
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

		// Token: 0x04001CB2 RID: 7346
		private TreeNode Node;

		// Token: 0x04001CB3 RID: 7347
		private ControlHolder Holder;

		// Token: 0x04001CB4 RID: 7348
		private int Index;
	}
}
