using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004DF RID: 1247
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class a : IEnumerator<Col>
	{
		// Token: 0x06005031 RID: 20529 RVA: 0x00218F18 File Offset: 0x00217118
		public a(XLColumnCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Cols = A_0;
		}

		// Token: 0x06005032 RID: 20530 RVA: 0x00218F35 File Offset: 0x00217135
		public Col get_Current()
		{
			return new Col(this.Cols[this.Index]);
		}

		// Token: 0x06005033 RID: 20531 RVA: 0x00218F4D File Offset: 0x0021714D
		public object get_Current1()
		{
			return new Col(this.Cols[this.Index]);
		}

		// Token: 0x06005034 RID: 20532 RVA: 0x00218F68 File Offset: 0x00217168
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Cols.Count;
		}

		// Token: 0x06005035 RID: 20533 RVA: 0x00218F9D File Offset: 0x0021719D
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06005036 RID: 20534 RVA: 0x00218FA6 File Offset: 0x002171A6
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06005037 RID: 20535 RVA: 0x00218FB9 File Offset: 0x002171B9
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400218D RID: 8589
		private XLColumnCollection Cols;

		// Token: 0x0400218E RID: 8590
		private int Index;

		// Token: 0x0400218F RID: 8591
		private bool disposedValue;
	}
}
