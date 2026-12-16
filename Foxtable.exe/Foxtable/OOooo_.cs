using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001B8 RID: 440
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OOooo_ : IEnumerator<ListViewRow>
	{
		// Token: 0x0600158E RID: 5518 RVA: 0x0009917B File Offset: 0x0009737B
		public OOooo_(System.Windows.Forms.ListView.ListViewItemCollection A_0)
		{
			this.index = -1;
			this.disposedValue = false;
			this.items = A_0;
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00099198 File Offset: 0x00097398
		public ListViewRow get_Current()
		{
			return new ListViewRow(this.items[this.index]);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000991B0 File Offset: 0x000973B0
		public object get_Current1()
		{
			return new ListViewRow(this.items[this.index]);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000991C8 File Offset: 0x000973C8
		public bool MoveNext()
		{
			this.index++;
			return this.index <= this.items.Count - 1;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x000991FF File Offset: 0x000973FF
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00099208 File Offset: 0x00097408
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0009921B File Offset: 0x0009741B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000863 RID: 2147
		private System.Windows.Forms.ListView.ListViewItemCollection items;

		// Token: 0x04000864 RID: 2148
		private int index;

		// Token: 0x04000865 RID: 2149
		private bool disposedValue;
	}
}
