using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000309 RID: 777
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OO_00_Ooo_ : IEnumerator<Col>
	{
		// Token: 0x060028DC RID: 10460 RVA: 0x00112626 File Offset: 0x00110826
		internal OO_00_Ooo_(Table A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Table = A_0;
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x00112644 File Offset: 0x00110844
		public Col get_Current()
		{
			return this.Table.Cols[this.Table.foxGrid.Cols[this.Index + this.Table.foxGrid.Cols.Fixed].Name];
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x00112698 File Offset: 0x00110898
		public object get_Current1()
		{
			return this.Table.Cols[this.Table.foxGrid.Cols[this.Index + this.Table.foxGrid.Cols.Fixed].Name];
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x001126EC File Offset: 0x001108EC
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

		// Token: 0x060028E0 RID: 10464 RVA: 0x00112783 File Offset: 0x00110983
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x0011278C File Offset: 0x0011098C
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x0011279F File Offset: 0x0011099F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040010DB RID: 4315
		private Table Table;

		// Token: 0x040010DC RID: 4316
		private int Index;

		// Token: 0x040010DD RID: 4317
		private bool disposedValue;
	}
}
