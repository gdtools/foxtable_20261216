using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200029B RID: 667
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0_oo0_ : IEnumerator<DataRow>
	{
		// Token: 0x06002187 RID: 8583 RVA: 0x000DE316 File Offset: 0x000DC516
		public o0_oo0_(DataRow[] A_0)
		{
			this._Index = -1;
			this.disposedValue = false;
			this._Rows = A_0;
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000DE333 File Offset: 0x000DC533
		public DataRow get_Current()
		{
			return new DataRow(this._Rows[this._Index]);
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x000DE347 File Offset: 0x000DC547
		public object get_Current1()
		{
			return new DataRow(this._Rows[this._Index]);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x000DE35C File Offset: 0x000DC55C
		public bool MoveNext()
		{
			this._Index++;
			return this._Index < this._Rows.Length;
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000DE38E File Offset: 0x000DC58E
		public void Reset()
		{
			this._Index = -1;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000DE397 File Offset: 0x000DC597
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000DE3AA File Offset: 0x000DC5AA
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000DD6 RID: 3542
		private DataRow[] _Rows;

		// Token: 0x04000DD7 RID: 3543
		private int _Index;

		// Token: 0x04000DD8 RID: 3544
		private bool disposedValue;
	}
}
