using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004FC RID: 1276
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class c : IEnumerator<Row>
	{
		// Token: 0x06005377 RID: 21367 RVA: 0x002565FA File Offset: 0x002547FA
		public c(XLRowCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Rows = A_0;
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x00256617 File Offset: 0x00254817
		public Row get_Current()
		{
			return new Row(this.Rows[this.Index]);
		}

		// Token: 0x06005379 RID: 21369 RVA: 0x0025662F File Offset: 0x0025482F
		public object get_Current1()
		{
			return new Row(this.Rows[this.Index]);
		}

		// Token: 0x0600537A RID: 21370 RVA: 0x00256648 File Offset: 0x00254848
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Rows.Count;
		}

		// Token: 0x0600537B RID: 21371 RVA: 0x0025667D File Offset: 0x0025487D
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x0600537C RID: 21372 RVA: 0x00256686 File Offset: 0x00254886
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x0600537D RID: 21373 RVA: 0x00256699 File Offset: 0x00254899
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040022A2 RID: 8866
		private XLRowCollection Rows;

		// Token: 0x040022A3 RID: 8867
		private int Index;

		// Token: 0x040022A4 RID: 8868
		private bool disposedValue;
	}
}
