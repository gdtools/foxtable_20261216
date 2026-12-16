using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000086 RID: 134
	internal class o_o___O___oO : C1DockingTab
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x0001BB45 File Offset: 0x00019D45
		public o_o___O___oO()
		{
			base.ParentChanged += this.ooOO.00__0.;
			base.VisualStyle = VisualStyle.Custom;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001BB66 File Offset: 0x00019D66
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null)
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(Main.O0.oOO00..O_o.00O_00_O_0.(), new object[]
				{
					this
				});
			}
		}
	}
}
