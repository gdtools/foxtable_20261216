using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000309 RID: 777
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MoveRowEventArgs
	{
		// Token: 0x06002A16 RID: 10774 RVA: 0x0012BDE4 File Offset: 0x00129FE4
		public MoveRowEventArgs(Table A_0, int A_1, int A_2)
		{
			this.oO0.__OO0__ooo. = A_0;
			this.oO0.__OO0__ooo. = A_1;
			this.ooO0o.000O___. = A_2;
		}

		/// <summary>
		/// 触发事件的表
		/// </summary>
		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x0012BE01 File Offset: 0x0012A001
		public Table Table
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
		}

		/// <summary>
		/// 移动前的位置
		/// </summary>
		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x0012BE09 File Offset: 0x0012A009
		public int OldIndex
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
		}

		/// <summary>
		/// 移动后的位置
		/// </summary>
		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06002A19 RID: 10777 RVA: 0x0012BE11 File Offset: 0x0012A011
		public int NewIndex
		{
			get
			{
				return this.ooO0o.000O___.;
			}
		}

		/// <summary>
		/// 设置为True，将取消移动行
		/// </summary>
		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x0012BE19 File Offset: 0x0012A019
		// (set) Token: 0x06002A1B RID: 10779 RVA: 0x0012BE21 File Offset: 0x0012A021
		public bool Cancel
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
			set
			{
				this.oO0.__OO0__ooo. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x0012BE2A File Offset: 0x0012A02A
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001167 RID: 4455
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001168 RID: 4456
		private int <<EMPTY_NAME>>;

		// Token: 0x04001169 RID: 4457
		private int <<EMPTY_NAME>>;

		// Token: 0x0400116A RID: 4458
		private bool <<EMPTY_NAME>>;
	}
}
