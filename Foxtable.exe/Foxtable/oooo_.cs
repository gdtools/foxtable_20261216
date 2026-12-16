using System;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x0200030E RID: 782
	internal class oooo_
	{
		// Token: 0x06002A39 RID: 10809 RVA: 0x0012BF90 File Offset: 0x0012A190
		public oooo_(Table A_0)
		{
			this.O_oOo__.0O__. = A_0;
			this.Oo_0_o__.o_oo_. = A_0.View.oOOo0.oO0oO0.();
			this.O_oOo__.0O__. = A_0.Position;
			this.O_oOo__.0O__. = A_0.foxGrid.ScrollPosition;
			A_0.StopRedraw();
			A_0.View.o0_000_O.OoOoo.(false);
			A_0.View.o00o._oOOoo.("False");
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x0012BFFC File Offset: 0x0012A1FC
		internal void <<EMPTY_NAME>>(Table A_0 = null)
		{
			this.O_oOo__.0O__..View.o00o._oOOoo.(this.Oo_0_o__.o_oo_.);
			this.O_oOo__.0O__..View.o0_000_O.OoOoo.(true);
			if (this.O_oOo__.0O__..o0.00o.(false) - 1 < this.O_oOo__.0O__. && this.O_oOo__.0O__..Position == this.O_oOo__.0O__..o0.00o.(false) - 1)
			{
				this.O_oOo__.0O__..View.o_._OO0_o__.();
				this.O_oOo__.0O__..View.oo0O.oo_O0__O.();
			}
			this.O_oOo__.0O__..Position = this.O_oOo__.0O__.;
			this.O_oOo__.0O__..foxGrid.ScrollPosition = this.O_oOo__.0O__.;
			if (this.O_oOo__.0O__. != A_0)
			{
				this.O_oOo__.0O__..ResumeRedraw();
			}
		}

		// Token: 0x0400117B RID: 4475
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400117C RID: 4476
		private string <<EMPTY_NAME>>;

		// Token: 0x0400117D RID: 4477
		private int <<EMPTY_NAME>>;

		// Token: 0x0400117E RID: 4478
		private Point <<EMPTY_NAME>>;
	}
}
