using System;

namespace Foxtable
{
	// Token: 0x02000026 RID: 38
	public class SaveExcelFlags
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00003337 File Offset: 0x00001537
		public SaveExcelFlags()
		{
			this.CellStyle = false;
			this.FixedCells = true;
			this.RowNumber = false;
			this.MergedRanges = false;
			this.SelectedOnly = false;
			this.VisibleOnly = true;
		}

		// Token: 0x040000D0 RID: 208
		public bool CellStyle;

		// Token: 0x040000D1 RID: 209
		public bool FixedCells;

		// Token: 0x040000D2 RID: 210
		public bool RowNumber;

		// Token: 0x040000D3 RID: 211
		public bool MergedRanges;

		// Token: 0x040000D4 RID: 212
		public bool SelectedOnly;

		// Token: 0x040000D5 RID: 213
		public bool VisibleOnly;
	}
}
