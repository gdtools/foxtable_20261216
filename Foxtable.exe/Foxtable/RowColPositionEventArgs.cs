using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200030A RID: 778
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowColPositionEventArgs
	{
		// Token: 0x06002A1D RID: 10781 RVA: 0x0012BE37 File Offset: 0x0012A037
		public RowColPositionEventArgs(Table A_0, int A_1)
		{
			this.oOO_O.__. = A_0;
			this.oOO_O.__. = A_1;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x0012BE4D File Offset: 0x0012A04D
		public Table Table
		{
			get
			{
				return this.oOO_O.__.;
			}
		}

		/// <summary>
		/// 位置
		/// </summary>
		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002A1F RID: 10783 RVA: 0x0012BE55 File Offset: 0x0012A055
		public int Position
		{
			get
			{
				return this.oOO_O.__.;
			}
		}

		/// <summary>
		/// 设置为True取消本次操作
		/// </summary>
		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x0012BE5D File Offset: 0x0012A05D
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x0012BE65 File Offset: 0x0012A065
		public bool Cancel
		{
			get
			{
				return this.o0oO__.0.;
			}
			set
			{
				this.o0oO__.0. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x0012BE6E File Offset: 0x0012A06E
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400116B RID: 4459
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400116C RID: 4460
		private int <<EMPTY_NAME>>;

		// Token: 0x0400116D RID: 4461
		private bool <<EMPTY_NAME>>;
	}
}
