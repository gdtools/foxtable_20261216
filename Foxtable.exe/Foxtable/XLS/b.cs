using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004FF RID: 1279
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class b : IEnumerator<Sheet>
	{
		// Token: 0x060053A8 RID: 21416 RVA: 0x002569A1 File Offset: 0x00254BA1
		public b(XLSheetCollection A_0)
		{
			this.o.o0__O_0oO. = -1;
			this.o.o0__O_0oO. = false;
			this.o.o0__O_0oO. = A_0;
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x002569BE File Offset: 0x00254BBE
		public Sheet get_Current()
		{
			return new Sheet(this.o.o0__O_0oO.[this.o.o0__O_0oO.]);
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x002569D6 File Offset: 0x00254BD6
		public object get_Current1()
		{
			return new Sheet(this.o.o0__O_0oO.[this.o.o0__O_0oO.]);
		}

		// Token: 0x060053AB RID: 21419 RVA: 0x002569F0 File Offset: 0x00254BF0
		public bool MoveNext()
		{
			this.o.o0__O_0oO.++;
			return this.o.o0__O_0oO. < this.o.o0__O_0oO..Count;
		}

		// Token: 0x060053AC RID: 21420 RVA: 0x00256A25 File Offset: 0x00254C25
		public void Reset()
		{
			this.o.o0__O_0oO. = -1;
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x00256A2E File Offset: 0x00254C2E
		protected virtual void Dispose(bool disposing)
		{
			if (!this.o.o0__O_0oO.)
			{
			}
			this.o.o0__O_0oO. = true;
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x00256A41 File Offset: 0x00254C41
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040022AA RID: 8874
		private XLSheetCollection <<EMPTY_NAME>>;

		// Token: 0x040022AB RID: 8875
		private int <<EMPTY_NAME>>;

		// Token: 0x040022AC RID: 8876
		private bool <<EMPTY_NAME>>;
	}
}
