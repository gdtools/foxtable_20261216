using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200043E RID: 1086
	internal class o_o_o_O__0_ : O0O0_O__0Ooo
	{
		// Token: 0x060048EE RID: 18670 RVA: 0x001F6018 File Offset: 0x001F4218
		internal o_o_o_O__0_(string A_0, TreeNode A_1, PropertyBase A_2)
		{
			this.Node = A_1;
			this.Obj = A_2;
			this.PropertyName = A_0;
			PropertyInfo property = A_2.GetType().GetProperty(A_0);
			this.Value = RuntimeHelpers.GetObjectValue(property.GetValue(A_2, null));
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x001F6060 File Offset: 0x001F4260
		internal void Undo()
		{
			TreeView treeView = (TreeView)this.Obj.Holder.ChildControl;
			if (treeView.SelectedNode != this.Node)
			{
				treeView.SelectedNode = this.Node;
				Application.DoEvents();
			}
			this.Obj.GetType().GetProperty(this.PropertyName).SetValue(this.Obj, RuntimeHelpers.GetObjectValue(this.Value), null);
			if (!this.Obj.Holder.Selected)
			{
				this.Obj.Holder.Selected = true;
			}
		}

		// Token: 0x04001D8A RID: 7562
		private string PropertyName;

		// Token: 0x04001D8B RID: 7563
		private TreeNode Node;

		// Token: 0x04001D8C RID: 7564
		private PropertyBase Obj;

		// Token: 0x04001D8D RID: 7565
		private object Value;
	}
}
