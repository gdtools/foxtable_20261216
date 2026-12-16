using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003D3 RID: 979
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ooO_O : IEnumerator<Foxtable.WinForm.TreeNode>
	{
		// Token: 0x06003FF4 RID: 16372 RVA: 0x001D21CC File Offset: 0x001D03CC
		public ooO_O(TreeNodeCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Nodes = A_0;
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x001D21E9 File Offset: 0x001D03E9
		public Foxtable.WinForm.TreeNode get_Current()
		{
			return new Foxtable.WinForm.TreeNode((oOOoO_)this.Nodes[this.Index]);
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x001D2206 File Offset: 0x001D0406
		public object get_Current1()
		{
			return new Foxtable.WinForm.TreeNode((oOOoO_)this.Nodes[this.Index]);
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x001D2224 File Offset: 0x001D0424
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Nodes.Count;
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x001D2259 File Offset: 0x001D0459
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x001D2262 File Offset: 0x001D0462
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003FFA RID: 16378 RVA: 0x001D2275 File Offset: 0x001D0475
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040019F7 RID: 6647
		private TreeNodeCollection Nodes;

		// Token: 0x040019F8 RID: 6648
		private int Index;

		// Token: 0x040019F9 RID: 6649
		private bool disposedValue;
	}
}
