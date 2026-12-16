using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200031B RID: 795
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class oOO : IEnumerator<Row>
	{
		// Token: 0x06002B3E RID: 11070 RVA: 0x001343A6 File Offset: 0x001325A6
		internal oOO(Table A_0)
		{
			this.index = -1;
			this.disposedValue = false;
			this.Table = A_0;
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x001343C3 File Offset: 0x001325C3
		public Row get_Current()
		{
			return this.Table[this.index, false];
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x001343D7 File Offset: 0x001325D7
		public object get_Current1()
		{
			return this.Table[this.index, false];
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x001343EC File Offset: 0x001325EC
		public bool MoveNext()
		{
			this.index++;
			return this.index <= this.Table.o0.00o.(false) - 1;
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x00134424 File Offset: 0x00132624
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0013442D File Offset: 0x0013262D
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x00134440 File Offset: 0x00132640
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040011B3 RID: 4531
		private Table Table;

		// Token: 0x040011B4 RID: 4532
		private int index;

		// Token: 0x040011B5 RID: 4533
		private bool disposedValue;
	}
}
