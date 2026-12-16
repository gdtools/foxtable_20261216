using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000031 RID: 49
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GlobalEvents
	{
		// Token: 0x0600004E RID: 78 RVA: 0x000045AA File Offset: 0x000027AA
		public GlobalEvents()
		{
			this.CurrentChanged = true;
			this.PositionChanged = true;
			this.AfterSelChange = true;
			this.AfterSelRangeChange = true;
		}

		// Token: 0x04000113 RID: 275
		public bool PrepareEdit;

		// Token: 0x04000114 RID: 276
		public bool StartEdit;

		// Token: 0x04000115 RID: 277
		public bool SetupEditor;

		// Token: 0x04000116 RID: 278
		public bool ValidateEdit;

		// Token: 0x04000117 RID: 279
		public bool AfterEdit;

		// Token: 0x04000118 RID: 280
		public bool CellButtonClick;

		// Token: 0x04000119 RID: 281
		public bool Click;

		// Token: 0x0400011A RID: 282
		public bool DoubleClick;

		// Token: 0x0400011B RID: 283
		public bool DoubleClickRowHeader;

		// Token: 0x0400011C RID: 284
		public bool ChangeEdit;

		// Token: 0x0400011D RID: 285
		public bool KeyPressEdit;

		// Token: 0x0400011E RID: 286
		public bool KeyDownEdit;

		// Token: 0x0400011F RID: 287
		public bool KeyUpEdit;

		// Token: 0x04000120 RID: 288
		public bool BeforeAttachFile;

		// Token: 0x04000121 RID: 289
		public bool BeforeOpenFile;

		// Token: 0x04000122 RID: 290
		public bool BeforeAddFile;

		// Token: 0x04000123 RID: 291
		public bool BeforeDeleteFile;

		// Token: 0x04000124 RID: 292
		public bool CurrentChanged;

		// Token: 0x04000125 RID: 293
		public bool PositionChanged;

		// Token: 0x04000126 RID: 294
		public bool BeforeSelChange;

		// Token: 0x04000127 RID: 295
		public bool BeforeSelRangeChange;

		// Token: 0x04000128 RID: 296
		public bool AfterSelChange;

		// Token: 0x04000129 RID: 297
		public bool AfterSelRangeChange;

		// Token: 0x0400012A RID: 298
		public bool BeforeDragColumn;

		// Token: 0x0400012B RID: 299
		public bool AfterDragColumn;

		// Token: 0x0400012C RID: 300
		public bool BeforeFreezeColumn;

		// Token: 0x0400012D RID: 301
		public bool AfterFreezeColumn;

		// Token: 0x0400012E RID: 302
		public bool BeforeResizeColumn;

		// Token: 0x0400012F RID: 303
		public bool AfterResizeColumn;

		// Token: 0x04000130 RID: 304
		public bool BeforeResizeRow;

		// Token: 0x04000131 RID: 305
		public bool AfterResizeRow;

		// Token: 0x04000132 RID: 306
		public bool AfterMoveRow;

		// Token: 0x04000133 RID: 307
		public bool DrawCell;

		// Token: 0x04000134 RID: 308
		public bool BeforeDrawRow;

		// Token: 0x04000135 RID: 309
		public bool DataColChanging;

		// Token: 0x04000136 RID: 310
		public bool DataColChanged;

		// Token: 0x04000137 RID: 311
		public bool DataRowAdding;

		// Token: 0x04000138 RID: 312
		public bool DataRowAdded;

		// Token: 0x04000139 RID: 313
		public bool DataRowDeleting;

		// Token: 0x0400013A RID: 314
		public bool DataRowDeleted;

		// Token: 0x0400013B RID: 315
		public bool BeforeAddDataRow;

		// Token: 0x0400013C RID: 316
		public bool BeforeDeleteDataRow;

		// Token: 0x0400013D RID: 317
		public bool DataRowLockedChanging;

		// Token: 0x0400013E RID: 318
		public bool DataRowLockedChanged;

		// Token: 0x0400013F RID: 319
		public bool BeforeShowContextMenu;

		// Token: 0x04000140 RID: 320
		public bool BeforeSaveDataRow;

		// Token: 0x04000141 RID: 321
		public bool AfterSaveDataRow;

		// Token: 0x04000142 RID: 322
		public bool BeforeCheckRow;

		// Token: 0x04000143 RID: 323
		public bool AfterCheckRow;

		// Token: 0x04000144 RID: 324
		public bool KeyDown;

		// Token: 0x04000145 RID: 325
		public bool KeyUp;

		// Token: 0x04000146 RID: 326
		public bool BeforeLoad;

		// Token: 0x04000147 RID: 327
		public bool AfterLoad;

		// Token: 0x04000148 RID: 328
		public bool BeforeFilter;

		// Token: 0x04000149 RID: 329
		public bool AfterFilter;

		// Token: 0x0400014A RID: 330
		public bool BeforeSort;

		// Token: 0x0400014B RID: 331
		public bool AfterSort;

		// Token: 0x0400014C RID: 332
		public bool BeforeMoveRow;

		// Token: 0x0400014D RID: 333
		public bool AfterScroll;

		// Token: 0x0400014E RID: 334
		public bool MouseEnterCell;

		// Token: 0x0400014F RID: 335
		public bool MouseLeaveCell;

		// Token: 0x04000150 RID: 336
		public bool MouseHoverCell;
	}
}
