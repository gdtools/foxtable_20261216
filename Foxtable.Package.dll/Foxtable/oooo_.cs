using System;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x020002FF RID: 767
	internal class oooo_
	{
		// Token: 0x0600281A RID: 10266 RVA: 0x0010CAEC File Offset: 0x0010ACEC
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

		// Token: 0x0600281B RID: 10267 RVA: 0x0010CB58 File Offset: 0x0010AD58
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

		// Token: 0x040010AB RID: 4267
		private Table <<EMPTY_NAME>>;

		// Token: 0x040010AC RID: 4268
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AD RID: 4269
		private int <<EMPTY_NAME>>;

		// Token: 0x040010AE RID: 4270
		private Point <<EMPTY_NAME>>;
	}
}
