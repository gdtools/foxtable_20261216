using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001AB RID: 427
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OOooo_ : IEnumerator<ListViewRow>
	{
		// Token: 0x0600143F RID: 5183 RVA: 0x00080D53 File Offset: 0x0007EF53
		public OOooo_(System.Windows.Forms.ListView.ListViewItemCollection A_0)
		{
			this.index = -1;
			this.disposedValue = false;
			this.items = A_0;
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00080D70 File Offset: 0x0007EF70
		public ListViewRow get_Current()
		{
			return new ListViewRow(this.items[this.index]);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00080D88 File Offset: 0x0007EF88
		public object get_Current1()
		{
			return new ListViewRow(this.items[this.index]);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00080DA0 File Offset: 0x0007EFA0
		public bool MoveNext()
		{
			this.index++;
			return this.index <= this.items.Count - 1;
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00080DD7 File Offset: 0x0007EFD7
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00080DE0 File Offset: 0x0007EFE0
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00080DF3 File Offset: 0x0007EFF3
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040007D6 RID: 2006
		private System.Windows.Forms.ListView.ListViewItemCollection items;

		// Token: 0x040007D7 RID: 2007
		private int index;

		// Token: 0x040007D8 RID: 2008
		private bool disposedValue;
	}
}
