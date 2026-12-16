using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020002AB RID: 683
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0_oo0_ : IEnumerator<DataRow>
	{
		// Token: 0x060023AC RID: 9132 RVA: 0x000FDEB2 File Offset: 0x000FC0B2
		public o0_oo0_(DataRow[] A_0)
		{
			this._Index = -1;
			this.disposedValue = false;
			this._Rows = A_0;
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000FDECF File Offset: 0x000FC0CF
		public DataRow get_Current()
		{
			return new DataRow(this._Rows[this._Index]);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000FDEE3 File Offset: 0x000FC0E3
		public object get_Current1()
		{
			return new DataRow(this._Rows[this._Index]);
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000FDEF8 File Offset: 0x000FC0F8
		public bool MoveNext()
		{
			this._Index++;
			return this._Index < this._Rows.Length;
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000FDF2A File Offset: 0x000FC12A
		public void Reset()
		{
			this._Index = -1;
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000FDF33 File Offset: 0x000FC133
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000FDF46 File Offset: 0x000FC146
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000EBC RID: 3772
		private DataRow[] _Rows;

		// Token: 0x04000EBD RID: 3773
		private int _Index;

		// Token: 0x04000EBE RID: 3774
		private bool disposedValue;
	}
}
