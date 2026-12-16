using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020000AA RID: 170
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CellClickEventArgs : RowColEventArgs
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x00026E9C File Offset: 0x0002509C
		public CellClickEventArgs(Table A_0, Row A_1, Col A_2, RecordGrid A_3, string A_4) : base(A_0, A_1, A_2, A_3)
		{
			this.OO.0o___. = A_4;
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00026EB1 File Offset: 0x000250B1
		public string Button
		{
			get
			{
				return this.OO.0o___.;
			}
		}

		// Token: 0x040001E5 RID: 485
		private string <<EMPTY_NAME>>;
	}
}
