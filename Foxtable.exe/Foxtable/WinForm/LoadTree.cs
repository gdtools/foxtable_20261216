using System;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 加载树
	/// </summary>
	// Token: 0x02000505 RID: 1285
	[o_00__("3370")]
	public class LoadTree : Control
	{
		// Token: 0x06005407 RID: 21511 RVA: 0x00257164 File Offset: 0x00255364
		internal LoadTree(O_oooO_ooOO A_0) : base(A_0, ControlTypeEnum.LoadTree)
		{
			this.O__o.O__. = A_0;
			A_0.oO__0O0._. = true;
		}

		/// <summary>
		/// 生成加载树
		/// </summary>
		/// <param name="Table">基于这个Table生成加载树</param>
		/// <param name="ColNames">指定分组列，不同的列之间用符号"|"隔开，例如"产品|客户"</param>
		/// <param name="PageRows">每页加载行数</param>
		/// <param name="DefaultFilter">初始加载条件</param>
		// Token: 0x06005408 RID: 21512 RVA: 0x00257180 File Offset: 0x00255380
		public void Build(Table Table, string ColNames, int PageRows, string DefaultFilter = "")
		{
			this.O__o.O__..O_O_0_.o_. = Table;
			this.O__o.O__..O._oo. = ColNames;
			this.O__o.O__..oO__0O0._. = DefaultFilter;
			Table.o._0o_o000. = PageRows;
			Table.oO0o.O. = Table.DataTable.LoadOver;
			this.O__o.O__..o00.O_00o.(ColNames);
			if (this.O__o.O__..o__OOO.o0_0O_.() != null)
			{
				this.O__o.O__..o__OOO.o0_0O_.().Visible = true;
			}
		}

		// Token: 0x040022B2 RID: 8882
		private O_oooO_ooOO <<EMPTY_NAME>>;
	}
}
