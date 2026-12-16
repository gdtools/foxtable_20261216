using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200030D RID: 781
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ValidateEditEventArgs
	{
		// Token: 0x06002A2F RID: 10799 RVA: 0x0012BF12 File Offset: 0x0012A112
		public ValidateEditEventArgs(Table A_0, Row A_1, Col A_2, string A_3, RecordGrid A_4)
		{
			this.O0O__.O_oo__. = A_0;
			this.O0O__.O_oo__. = A_1;
			this.O0O__.O_oo__. = A_2;
			this.O0O__.O_oo__. = A_3;
			this.O0O__.O_oo__. = A_4;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x0012BF3F File Offset: 0x0012A13F
		public Table Table
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		/// <summary>
		/// 触发事件的Row
		/// </summary>
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x0012BF47 File Offset: 0x0012A147
		public Row Row
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		/// <summary>
		/// 触发事件的Col
		/// </summary>
		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x0012BF4F File Offset: 0x0012A14F
		public Col Col
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		/// <summary>
		/// 输入的文本内容
		/// </summary>
		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x0012BF57 File Offset: 0x0012A157
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x0012BF5F File Offset: 0x0012A15F
		public string Text
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
			set
			{
				this.O0O__.O_oo__. = value;
			}
		}

		/// <summary>
		/// 设为True表示无法通过验证，禁止退出编辑模式
		/// </summary>
		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x0012BF68 File Offset: 0x0012A168
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x0012BF70 File Offset: 0x0012A170
		public bool Cancel
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
			set
			{
				this.O0O__.O_oo__. = value;
			}
		}

		/// <summary>
		/// 如果是在记录窗口编辑，则返回RecordGrid对象
		/// </summary>
		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x0012BF79 File Offset: 0x0012A179
		public RecordGrid RecordGrid
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x0012BF81 File Offset: 0x0012A181
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001175 RID: 4469
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001176 RID: 4470
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001177 RID: 4471
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001178 RID: 4472
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001179 RID: 4473
		private string <<EMPTY_NAME>>;

		// Token: 0x0400117A RID: 4474
		private RecordGrid <<EMPTY_NAME>>;
	}
}
