using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FD RID: 765
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CellRangeChangeEventArgs
	{
		// Token: 0x060029A4 RID: 10660 RVA: 0x0012B239 File Offset: 0x00129439
		public CellRangeChangeEventArgs(Table A_0, CellRange A_1, CellRange A_2)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
			this.o_O__o_o.0O00O. = A_2;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x0012B256 File Offset: 0x00129456
		public Table Table
		{
			get
			{
				return this.OO00.00.;
			}
		}

		/// <summary>
		/// 操作前选定的区域
		/// </summary>
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x0012B25E File Offset: 0x0012945E
		public CellRange OldRange
		{
			get
			{
				return this.OO00.00.;
			}
		}

		/// <summary>
		/// 操作后选定的区域
		/// </summary>
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x0012B266 File Offset: 0x00129466
		public CellRange NewRange
		{
			get
			{
				return this.o_O__o_o.0O00O.;
			}
		}

		/// <summary>
		/// 取消本次操作
		/// </summary>
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060029A8 RID: 10664 RVA: 0x0012B26E File Offset: 0x0012946E
		// (set) Token: 0x060029A9 RID: 10665 RVA: 0x0012B276 File Offset: 0x00129476
		public bool Cancel
		{
			get
			{
				return this.OO00.00.;
			}
			set
			{
				this.OO00.00. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060029AA RID: 10666 RVA: 0x0012B27F File Offset: 0x0012947F
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001133 RID: 4403
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001134 RID: 4404
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04001135 RID: 4405
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04001136 RID: 4406
		private bool <<EMPTY_NAME>>;
	}
}
