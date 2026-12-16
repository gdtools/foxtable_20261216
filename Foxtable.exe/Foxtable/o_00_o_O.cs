using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001B1 RID: 433
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_00_o_O : IEnumerator<ListViewColumn>
	{
		// Token: 0x0600152C RID: 5420 RVA: 0x00098539 File Offset: 0x00096739
		public o_00_o_O(System.Windows.Forms.ListView.ColumnHeaderCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Columns = A_0;
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x00098556 File Offset: 0x00096756
		public ListViewColumn get_Current()
		{
			return new ListViewColumn(this.Columns[this.Index]);
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0009856E File Offset: 0x0009676E
		public object get_Current1()
		{
			return new ListViewColumn(this.Columns[this.Index]);
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x00098588 File Offset: 0x00096788
		public bool MoveNext()
		{
			this.Index++;
			return this.Index <= this.Columns.Count - 1;
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x000985BF File Offset: 0x000967BF
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000985C8 File Offset: 0x000967C8
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000985DB File Offset: 0x000967DB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000855 RID: 2133
		private System.Windows.Forms.ListView.ColumnHeaderCollection Columns;

		// Token: 0x04000856 RID: 2134
		private int Index;

		// Token: 0x04000857 RID: 2135
		private bool disposedValue;
	}
}
