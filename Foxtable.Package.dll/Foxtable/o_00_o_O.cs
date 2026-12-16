using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001A4 RID: 420
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_00_o_O : IEnumerator<ListViewColumn>
	{
		// Token: 0x060013DD RID: 5085 RVA: 0x00080111 File Offset: 0x0007E311
		public o_00_o_O(System.Windows.Forms.ListView.ColumnHeaderCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Columns = A_0;
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0008012E File Offset: 0x0007E32E
		public ListViewColumn get_Current()
		{
			return new ListViewColumn(this.Columns[this.Index]);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00080146 File Offset: 0x0007E346
		public object get_Current1()
		{
			return new ListViewColumn(this.Columns[this.Index]);
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00080160 File Offset: 0x0007E360
		public bool MoveNext()
		{
			this.Index++;
			return this.Index <= this.Columns.Count - 1;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00080197 File Offset: 0x0007E397
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x000801A0 File Offset: 0x0007E3A0
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x000801B3 File Offset: 0x0007E3B3
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040007C8 RID: 1992
		private System.Windows.Forms.ListView.ColumnHeaderCollection Columns;

		// Token: 0x040007C9 RID: 1993
		private int Index;

		// Token: 0x040007CA RID: 1994
		private bool disposedValue;
	}
}
