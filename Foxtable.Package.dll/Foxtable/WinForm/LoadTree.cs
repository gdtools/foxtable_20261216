using System;

namespace Foxtable.WinForm
{
	// Token: 0x020004F2 RID: 1266
	[o_00__("3370")]
	public class LoadTree : Control
	{
		// Token: 0x0600511D RID: 20765 RVA: 0x0021A2AC File Offset: 0x002184AC
		internal LoadTree(O_oooO_ooOO A_0) : base(A_0, ControlTypeEnum.LoadTree)
		{
			this.O__o.O__. = A_0;
			A_0.oO__0O0._. = true;
		}

		// Token: 0x0600511E RID: 20766 RVA: 0x0021A2C8 File Offset: 0x002184C8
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

		// Token: 0x040021C0 RID: 8640
		private O_oooO_ooOO <<EMPTY_NAME>>;
	}
}
