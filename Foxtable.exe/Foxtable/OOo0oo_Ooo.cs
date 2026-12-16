using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200008E RID: 142
	internal class OOo0oo_Ooo : C1DockingTabPage
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x0002DEB4 File Offset: 0x0002C0B4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O0ooO00o_o.__o..foxGrid != null && !this.O0ooO00o_o.__o..foxGrid.Disposing && !this.O0ooO00o_o.__o..foxGrid.IsDisposed && this.O0ooO00o_o.__o..foxGrid.CanFocus)
			{
				this.O0ooO00o_o.__o..foxGrid.Focus();
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0002DF18 File Offset: 0x0002C118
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

		// Token: 0x04000166 RID: 358
		internal Table <<EMPTY_NAME>>;
	}
}
