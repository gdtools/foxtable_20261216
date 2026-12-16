using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000093 RID: 147
	internal class o_o___O___oO : C1DockingTab
	{
		// Token: 0x060005AC RID: 1452 RVA: 0x0002E631 File Offset: 0x0002C831
		public o_o___O___oO()
		{
			base.ParentChanged += this.ooOO.00__0.;
			base.VisualStyle = VisualStyle.Custom;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002E652 File Offset: 0x0002C852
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
