using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004EC RID: 1260
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class b : IEnumerator<Sheet>
	{
		// Token: 0x060050BE RID: 20670 RVA: 0x00219AE9 File Offset: 0x00217CE9
		public b(XLSheetCollection A_0)
		{
			this.o.o0__O_0oO. = -1;
			this.o.o0__O_0oO. = false;
			this.o.o0__O_0oO. = A_0;
		}

		// Token: 0x060050BF RID: 20671 RVA: 0x00219B06 File Offset: 0x00217D06
		public Sheet get_Current()
		{
			return new Sheet(this.o.o0__O_0oO.[this.o.o0__O_0oO.]);
		}

		// Token: 0x060050C0 RID: 20672 RVA: 0x00219B1E File Offset: 0x00217D1E
		public object get_Current1()
		{
			return new Sheet(this.o.o0__O_0oO.[this.o.o0__O_0oO.]);
		}

		// Token: 0x060050C1 RID: 20673 RVA: 0x00219B38 File Offset: 0x00217D38
		public bool MoveNext()
		{
			this.o.o0__O_0oO.++;
			return this.o.o0__O_0oO. < this.o.o0__O_0oO..Count;
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x00219B6D File Offset: 0x00217D6D
		public void Reset()
		{
			this.o.o0__O_0oO. = -1;
		}

		// Token: 0x060050C3 RID: 20675 RVA: 0x00219B76 File Offset: 0x00217D76
		protected virtual void Dispose(bool disposing)
		{
			if (!this.o.o0__O_0oO.)
			{
			}
			this.o.o0__O_0oO. = true;
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x00219B89 File Offset: 0x00217D89
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040021B8 RID: 8632
		private XLSheetCollection <<EMPTY_NAME>>;

		// Token: 0x040021B9 RID: 8633
		private int <<EMPTY_NAME>>;

		// Token: 0x040021BA RID: 8634
		private bool <<EMPTY_NAME>>;
	}
}
