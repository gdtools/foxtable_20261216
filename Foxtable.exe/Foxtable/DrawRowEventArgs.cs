using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000302 RID: 770
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawRowEventArgs
	{
		// Token: 0x060029DC RID: 10716 RVA: 0x0012B9B8 File Offset: 0x00129BB8
		public DrawRowEventArgs(Table A_0, Row A_1, int A_2)
		{
			this.O0oO__o.OooOo. = A_0;
			this.O0oO__o.OooOo. = A_1;
			this.O0oO__o.OooOo. = A_2;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x0012B9D5 File Offset: 0x00129BD5
		public Table Table
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
		}

		/// <summary>
		/// 触发事件的行
		/// </summary>
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060029DE RID: 10718 RVA: 0x0012B9DD File Offset: 0x00129BDD
		public Row Row
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
		}

		/// <summary>
		/// 设置行高
		/// </summary>
		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x0012B9E5 File Offset: 0x00129BE5
		// (set) Token: 0x060029E0 RID: 10720 RVA: 0x0012B9ED File Offset: 0x00129BED
		public int Height
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
			set
			{
				this.O0oO__o.OooOo. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060029E1 RID: 10721 RVA: 0x0012B9F6 File Offset: 0x00129BF6
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001150 RID: 4432
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001151 RID: 4433
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001152 RID: 4434
		private int <<EMPTY_NAME>>;
	}
}
