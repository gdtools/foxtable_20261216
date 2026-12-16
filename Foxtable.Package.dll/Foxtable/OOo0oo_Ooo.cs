using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000081 RID: 129
	internal class OOo0oo_Ooo : C1DockingTabPage
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x0001B3C8 File Offset: 0x000195C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0ooO00o_o.__o..foxGrid != null && !this.O0ooO00o_o.__o..foxGrid.Disposing && !this.O0ooO00o_o.__o..foxGrid.IsDisposed && this.O0ooO00o_o.__o..foxGrid.CanFocus)
			{
				this.O0ooO00o_o.__o..foxGrid.Focus();
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001B42C File Offset: 0x0001962C
		internal OOo0oo_Ooo(Table A_0)
		{
			base.GotFocus += this.OO.Oo0ooO_.;
			this.O0ooO00o_o.__o. = A_0;
			base.Name = A_0.Name;
			if (A_0.foxGrid.Parent == null)
			{
				base.Controls.Clear();
				base.Controls.Add(A_0.foxGrid);
			}
		}

		// Token: 0x040000FB RID: 251
		internal Table <<EMPTY_NAME>>;
	}
}
