using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004F2 RID: 1266
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class a : IEnumerator<Col>
	{
		// Token: 0x0600531B RID: 21275 RVA: 0x00255DD0 File Offset: 0x00253FD0
		public a(XLColumnCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Cols = A_0;
		}

		// Token: 0x0600531C RID: 21276 RVA: 0x00255DED File Offset: 0x00253FED
		public Col get_Current()
		{
			return new Col(this.Cols[this.Index]);
		}

		// Token: 0x0600531D RID: 21277 RVA: 0x00255E05 File Offset: 0x00254005
		public object get_Current1()
		{
			return new Col(this.Cols[this.Index]);
		}

		// Token: 0x0600531E RID: 21278 RVA: 0x00255E20 File Offset: 0x00254020
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Cols.Count;
		}

		// Token: 0x0600531F RID: 21279 RVA: 0x00255E55 File Offset: 0x00254055
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06005320 RID: 21280 RVA: 0x00255E5E File Offset: 0x0025405E
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06005321 RID: 21281 RVA: 0x00255E71 File Offset: 0x00254071
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400227F RID: 8831
		private XLColumnCollection Cols;

		// Token: 0x04002280 RID: 8832
		private int Index;

		// Token: 0x04002281 RID: 8833
		private bool disposedValue;
	}
}
