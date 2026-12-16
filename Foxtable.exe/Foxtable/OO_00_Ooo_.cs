using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000318 RID: 792
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OO_00_Ooo_ : IEnumerator<Col>
	{
		// Token: 0x06002AFB RID: 11003 RVA: 0x00131ACA File Offset: 0x0012FCCA
		internal OO_00_Ooo_(Table A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Table = A_0;
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x00131AE8 File Offset: 0x0012FCE8
		public Col get_Current()
		{
			return this.Table.Cols[this.Table.foxGrid.Cols[this.Index + this.Table.foxGrid.Cols.Fixed].Name];
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x00131B3C File Offset: 0x0012FD3C
		public object get_Current1()
		{
			return this.Table.Cols[this.Table.foxGrid.Cols[this.Index + this.Table.foxGrid.Cols.Fixed].Name];
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x00131B90 File Offset: 0x0012FD90
		public bool MoveNext()
		{
			this.Index++;
			oO0__0Oo0 oO0__0Oo = this.Table.foxGrid;
			bool flag;
			if (this.Index + oO0__0Oo.Cols.Fixed > oO0__0Oo.Cols.Count - 1)
			{
				flag = false;
			}
			else
			{
				string name = this.Table.foxGrid.Cols[this.Index + this.Table.foxGrid.Cols.Fixed].Name;
				flag = (!O__OO0__O.oO0.o0O..Contains(name) || flag);
			}
			return flag;
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x00131C27 File Offset: 0x0012FE27
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x00131C30 File Offset: 0x0012FE30
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x00131C43 File Offset: 0x0012FE43
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040011AB RID: 4523
		private Table Table;

		// Token: 0x040011AC RID: 4524
		private int Index;

		// Token: 0x040011AD RID: 4525
		private bool disposedValue;
	}
}
