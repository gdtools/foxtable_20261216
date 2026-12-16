using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200030C RID: 780
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOO : IEnumerator<Row>
	{
		// Token: 0x0600291F RID: 10527 RVA: 0x00114F02 File Offset: 0x00113102
		internal oOO(Table A_0)
		{
			this.index = -1;
			this.disposedValue = false;
			this.Table = A_0;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x00114F1F File Offset: 0x0011311F
		public Row get_Current()
		{
			return this.Table[this.index, false];
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x00114F33 File Offset: 0x00113133
		public object get_Current1()
		{
			return this.Table[this.index, false];
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x00114F48 File Offset: 0x00113148
		public bool MoveNext()
		{
			this.index++;
			return this.index <= this.Table.o0.00o.(false) - 1;
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x00114F80 File Offset: 0x00113180
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x00114F89 File Offset: 0x00113189
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x00114F9C File Offset: 0x0011319C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040010E3 RID: 4323
		private Table Table;

		// Token: 0x040010E4 RID: 4324
		private int index;

		// Token: 0x040010E5 RID: 4325
		private bool disposedValue;
	}
}
