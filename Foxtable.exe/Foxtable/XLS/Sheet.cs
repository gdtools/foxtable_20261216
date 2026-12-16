using System;
using System.ComponentModel;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	/// <summary>
	/// Excel工作表
	/// </summary>
	// Token: 0x020004FD RID: 1277
	public class Sheet
	{
		// Token: 0x0600537E RID: 21374 RVA: 0x002566A8 File Offset: 0x002548A8
		internal Sheet(XLSheet A_0)
		{
			this.o.o0__O_0oO. = A_0;
			this.O.O_oo0o0_0o. = new PrintSetting(A_0.PrintSettings);
		}

		/// <summary>
		/// 打印设置
		/// </summary>
		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x0600537F RID: 21375 RVA: 0x002566C8 File Offset: 0x002548C8
		[o_00__("1312")]
		public PrintSetting PrintSetting
		{
			get
			{
				return this.O.O_oo0o0_0o.;
			}
		}

		/// <summary>
		/// 返回或设置默认列宽，单位为像素
		/// </summary>
		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06005380 RID: 21376 RVA: 0x002566D0 File Offset: 0x002548D0
		// (set) Token: 0x06005381 RID: 21377 RVA: 0x002566E3 File Offset: 0x002548E3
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

		/// <summary>
		/// 返回或设置默认行高，单位为像素
		/// </summary>
		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06005382 RID: 21378 RVA: 0x002566F7 File Offset: 0x002548F7
		// (set) Token: 0x06005383 RID: 21379 RVA: 0x0025670A File Offset: 0x0025490A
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

		/// <summary>
		/// 设置网格线颜色
		/// </summary>
		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x0025671E File Offset: 0x0025491E
		// (set) Token: 0x06005385 RID: 21381 RVA: 0x0025672B File Offset: 0x0025492B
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

		/// <summary>
		/// 是否显示网格线
		/// </summary>
		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x00256739 File Offset: 0x00254939
		// (set) Token: 0x06005387 RID: 21383 RVA: 0x00256746 File Offset: 0x00254946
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

		/// <summary>
		/// 是否显示表头
		/// </summary>
		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x00256754 File Offset: 0x00254954
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x00256761 File Offset: 0x00254961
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

		/// <summary>
		/// 是否显示此工作表
		/// </summary>
		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x0025676F File Offset: 0x0025496F
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x0025677C File Offset: 0x0025497C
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

		/// <summary>
		/// 是否锁定此工作表，禁止用户编辑
		/// </summary>
		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x0600538C RID: 21388 RVA: 0x0025678A File Offset: 0x0025498A
		// (set) Token: 0x0600538D RID: 21389 RVA: 0x00256797 File Offset: 0x00254997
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

		/// <summary>
		/// 返回行的集合，可以通过此集合获得指定位置的行
		/// </summary>
		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x002567A5 File Offset: 0x002549A5
		public RowCollection Rows
		{
			get
			{
				if (this.O.O_oo0o0_0o. == null)
				{
					this.O.O_oo0o0_0o. = new RowCollection(this.o.o0__O_0oO..Rows);
				}
				return this.O.O_oo0o0_0o.;
			}
		}

		/// <summary>
		/// 返回列的集合，可以通过此集合获得指定位置的列
		/// </summary>
		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x002567CB File Offset: 0x002549CB
		public ColColection Cols
		{
			get
			{
				if (this.O.O_oo0o0_0o. == null)
				{
					this.O.O_oo0o0_0o. = new ColColection(this.o.o0__O_0oO..Columns);
				}
				return this.O.O_oo0o0_0o.;
			}
		}

		// Token: 0x17001246 RID: 4678
		[EditorBrowsable(EditorBrowsableState.Always)]
		public Cell this[int Row, int Col]
		{
			get
			{
				return new Cell(this.o.o0__O_0oO., Row, Col);
			}
		}

		/// <summary>
		/// 合并单元格
		/// </summary>
		/// <param name="RowFrom">合并起始行</param>
		/// <param name="ColFrom">合并起始列</param>
		/// <param name="RowCount">合并行数</param>
		/// <param name="ColCount">合并列数</param>
		// Token: 0x06005391 RID: 21393 RVA: 0x00256800 File Offset: 0x00254A00
		[o_00__("1153")]
		public void MergeCell(int RowFrom, int ColFrom, int RowCount, int ColCount)
		{
			this.o.o0__O_0oO..MergedCells.Add(RowFrom, ColFrom, RowCount, ColCount);
		}

		/// <summary>
		/// 用于取消所有合并单元格
		/// </summary>
		// Token: 0x06005392 RID: 21394 RVA: 0x00256818 File Offset: 0x00254A18
		public void ClearMergedCells()
		{
			this.o.o0__O_0oO..MergedCells.Clear();
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06005393 RID: 21395 RVA: 0x0025682A File Offset: 0x00254A2A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public XLPrintSettings PrintSettings
		{
			get
			{
				return this.o.o0__O_0oO..PrintSettings;
			}
		}

		/// <summary>
		/// 返回或设置工作表名称
		/// </summary>
		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x00256837 File Offset: 0x00254A37
		// (set) Token: 0x06005395 RID: 21397 RVA: 0x00256844 File Offset: 0x00254A44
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

		// Token: 0x040022A5 RID: 8869
		internal XLSheet <<EMPTY_NAME>>;

		// Token: 0x040022A6 RID: 8870
		private PrintSetting <<EMPTY_NAME>>;

		// Token: 0x040022A7 RID: 8871
		private RowCollection <<EMPTY_NAME>>;

		// Token: 0x040022A8 RID: 8872
		private ColColection <<EMPTY_NAME>>;
	}
}
