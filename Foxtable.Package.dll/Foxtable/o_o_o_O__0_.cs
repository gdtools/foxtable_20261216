using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200042E RID: 1070
	internal class o_o_o_O__0_ : O0O0_O__0Ooo
	{
		// Token: 0x0600463F RID: 17983 RVA: 0x001C632C File Offset: 0x001C452C
		internal o_o_o_O__0_(string A_0, TreeNode A_1, PropertyBase A_2)
		{
			this.Node = A_1;
			this.Obj = A_2;
			this.PropertyName = A_0;
			PropertyInfo property = A_2.GetType().GetProperty(A_0);
			this.Value = RuntimeHelpers.GetObjectValue(property.GetValue(A_2, null));
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x001C6374 File Offset: 0x001C4574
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

		// Token: 0x04001CB5 RID: 7349
		private string PropertyName;

		// Token: 0x04001CB6 RID: 7350
		private TreeNode Node;

		// Token: 0x04001CB7 RID: 7351
		private PropertyBase Obj;

		// Token: 0x04001CB8 RID: 7352
		private object Value;
	}
}
