using System;
using System.ComponentModel;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004EA RID: 1258
	public class Sheet
	{
		// Token: 0x06005094 RID: 20628 RVA: 0x002197F0 File Offset: 0x002179F0
		internal Sheet(XLSheet A_0)
		{
			this.o.o0__O_0oO. = A_0;
			this.O.O_oo0o0_0o. = new PrintSetting(A_0.PrintSettings);
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06005095 RID: 20629 RVA: 0x00219810 File Offset: 0x00217A10
		[o_00__("1312")]
		public PrintSetting PrintSetting
		{
			get
			{
				return this.O.O_oo0o0_0o.;
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06005096 RID: 20630 RVA: 0x00219818 File Offset: 0x00217A18
		// (set) Token: 0x06005097 RID: 20631 RVA: 0x0021982B File Offset: 0x00217A2B
		[o_00__("1152")]
		public int DefaultColumnWidth
		{
			get
			{
				return C1XLBook.TwipsToPixels((double)this.o.o0__O_0oO..DefaultColumnWidth);
			}
			set
			{
				this.o.o0__O_0oO..DefaultColumnWidth = C1XLBook.PixelsToTwips((double)value);
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06005098 RID: 20632 RVA: 0x0021983F File Offset: 0x00217A3F
		// (set) Token: 0x06005099 RID: 20633 RVA: 0x00219852 File Offset: 0x00217A52
		[o_00__("1152")]
		public int DefaultRowHeight
		{
			get
			{
				return C1XLBook.TwipsToPixels((double)this.o.o0__O_0oO..DefaultRowHeight);
			}
			set
			{
				this.o.o0__O_0oO..DefaultRowHeight = C1XLBook.PixelsToTwips((double)value);
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x0600509A RID: 20634 RVA: 0x00219866 File Offset: 0x00217A66
		// (set) Token: 0x0600509B RID: 20635 RVA: 0x00219873 File Offset: 0x00217A73
		[o_00__("1152")]
		public Color GridColor
		{
			get
			{
				return this.o.o0__O_0oO..GridColor;
			}
			set
			{
				this.o.o0__O_0oO..GridColor = value;
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x0600509C RID: 20636 RVA: 0x00219881 File Offset: 0x00217A81
		// (set) Token: 0x0600509D RID: 20637 RVA: 0x0021988E File Offset: 0x00217A8E
		[o_00__("1152")]
		public bool ShowGridLines
		{
			get
			{
				return this.o.o0__O_0oO..ShowGridLines;
			}
			set
			{
				this.o.o0__O_0oO..ShowGridLines = value;
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600509E RID: 20638 RVA: 0x0021989C File Offset: 0x00217A9C
		// (set) Token: 0x0600509F RID: 20639 RVA: 0x002198A9 File Offset: 0x00217AA9
		[o_00__("1152")]
		public bool ShowHeaders
		{
			get
			{
				return this.o.o0__O_0oO..ShowHeaders;
			}
			set
			{
				this.o.o0__O_0oO..ShowHeaders = value;
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x060050A0 RID: 20640 RVA: 0x002198B7 File Offset: 0x00217AB7
		// (set) Token: 0x060050A1 RID: 20641 RVA: 0x002198C4 File Offset: 0x00217AC4
		[o_00__("1152")]
		public bool Visible
		{
			get
			{
				return this.o.o0__O_0oO..Visible;
			}
			set
			{
				this.o.o0__O_0oO..Visible = true;
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x060050A2 RID: 20642 RVA: 0x002198D2 File Offset: 0x00217AD2
		// (set) Token: 0x060050A3 RID: 20643 RVA: 0x002198DF File Offset: 0x00217ADF
		[o_00__("1152")]
		public bool Locked
		{
			get
			{
				return this.o.o0__O_0oO..Locked;
			}
			set
			{
				this.o.o0__O_0oO..Locked = true;
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x060050A4 RID: 20644 RVA: 0x002198ED File Offset: 0x00217AED
		public RowCollection Rows
		{
			get
			{
				if (this.a == null)
				{
					this.a = new RowCollection(this.o.o0__O_0oO..Rows);
				}
				return this.a;
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060050A5 RID: 20645 RVA: 0x00219913 File Offset: 0x00217B13
		public ColColection Cols
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ColColection(this.o.o0__O_0oO..Columns);
				}
				return this.a;
			}
		}

		// Token: 0x17001241 RID: 4673
		[EditorBrowsable(EditorBrowsableState.Always)]
		public Cell this[int Row, int Col]
		{
			get
			{
				return new Cell(this.o.o0__O_0oO., Row, Col);
			}
		}

		// Token: 0x060050A7 RID: 20647 RVA: 0x00219948 File Offset: 0x00217B48
		[o_00__("1153")]
		public void MergeCell(int RowFrom, int ColFrom, int RowCount, int ColCount)
		{
			this.o.o0__O_0oO..MergedCells.Add(RowFrom, ColFrom, RowCount, ColCount);
		}

		// Token: 0x060050A8 RID: 20648 RVA: 0x00219960 File Offset: 0x00217B60
		public void ClearMergedCells()
		{
			this.o.o0__O_0oO..MergedCells.Clear();
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060050A9 RID: 20649 RVA: 0x00219972 File Offset: 0x00217B72
		[EditorBrowsable(EditorBrowsableState.Never)]
		public XLPrintSettings PrintSettings
		{
			get
			{
				return this.o.o0__O_0oO..PrintSettings;
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060050AA RID: 20650 RVA: 0x0021997F File Offset: 0x00217B7F
		// (set) Token: 0x060050AB RID: 20651 RVA: 0x0021998C File Offset: 0x00217B8C
		public string Name
		{
			get
			{
				return this.o.o0__O_0oO..Name;
			}
			set
			{
				this.o.o0__O_0oO..Name = value;
			}
		}

		// Token: 0x040021B3 RID: 8627
		internal XLSheet <<EMPTY_NAME>>;

		// Token: 0x040021B4 RID: 8628
		private PrintSetting <<EMPTY_NAME>>;

		// Token: 0x040021B5 RID: 8629
		private RowCollection a;

		// Token: 0x040021B6 RID: 8630
		private ColColection a;
	}
}
