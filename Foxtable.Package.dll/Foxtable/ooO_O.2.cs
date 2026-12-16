using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003C3 RID: 963
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ooO_O : IEnumerator<Foxtable.WinForm.TreeNode>
	{
		// Token: 0x06003D87 RID: 15751 RVA: 0x001AC828 File Offset: 0x001AAA28
		public ooO_O(TreeNodeCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Nodes = A_0;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x001AC845 File Offset: 0x001AAA45
		public Foxtable.WinForm.TreeNode get_Current()
		{
			return new Foxtable.WinForm.TreeNode((oOOoO_)this.Nodes[this.Index]);
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x001AC862 File Offset: 0x001AAA62
		public object get_Current1()
		{
			return new Foxtable.WinForm.TreeNode((oOOoO_)this.Nodes[this.Index]);
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x001AC880 File Offset: 0x001AAA80
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Nodes.Count;
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x001AC8B5 File Offset: 0x001AAAB5
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x001AC8BE File Offset: 0x001AAABE
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x001AC8D1 File Offset: 0x001AAAD1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001927 RID: 6439
		private TreeNodeCollection Nodes;

		// Token: 0x04001928 RID: 6440
		private int Index;

		// Token: 0x04001929 RID: 6441
		private bool disposedValue;
	}
}
