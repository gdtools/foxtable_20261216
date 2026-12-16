using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004E9 RID: 1257
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class c : IEnumerator<Row>
	{
		// Token: 0x0600508D RID: 20621 RVA: 0x00219742 File Offset: 0x00217942
		public c(XLRowCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Rows = A_0;
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x0021975F File Offset: 0x0021795F
		public Row get_Current()
		{
			return new Row(this.Rows[this.Index]);
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x00219777 File Offset: 0x00217977
		public object get_Current1()
		{
			return new Row(this.Rows[this.Index]);
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x00219790 File Offset: 0x00217990
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Rows.Count;
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x002197C5 File Offset: 0x002179C5
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x002197CE File Offset: 0x002179CE
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x002197E1 File Offset: 0x002179E1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040021B0 RID: 8624
		private XLRowCollection Rows;

		// Token: 0x040021B1 RID: 8625
		private int Index;

		// Token: 0x040021B2 RID: 8626
		private bool disposedValue;
	}
}
