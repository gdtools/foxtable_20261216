using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003A5 RID: 933
	internal class o0oo0OoO_o : GroupBox, O_00
	{
		// Token: 0x06003D1B RID: 15643 RVA: 0x001BCF1C File Offset: 0x001BB11C
		public o0oo0OoO_o()
		{
			base.MouseMove += this.oOO0Oo_._0_o.;
			base.MouseUp += this.o___O.__oOo0o.;
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x001BCF48 File Offset: 0x001BB148
		public int <<EMPTY_NAME>>()
		{
			return this.o___O.__oOo0o.;
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x001BCF50 File Offset: 0x001BB150
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o___O.__oOo0o. = A_0;
		}

		// Token: 0x06003D1E RID: 15646 RVA: 0x001BCF59 File Offset: 0x001BB159
		public int <<EMPTY_NAME>>()
		{
			return this.oOO._oo_.;
		}

		// Token: 0x06003D1F RID: 15647 RVA: 0x001BCF61 File Offset: 0x001BB161
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oOO._oo_. = A_0;
		}

		// Token: 0x06003D20 RID: 15648 RVA: 0x001BCF6A File Offset: 0x001BB16A
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003D21 RID: 15649 RVA: 0x001BCF78 File Offset: 0x001BB178
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06003D22 RID: 15650 RVA: 0x001BCF85 File Offset: 0x001BB185
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				this.Refresh();
			}
		}

		// Token: 0x06003D23 RID: 15651 RVA: 0x001BCF9A File Offset: 0x001BB19A
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.Refresh();
		}

		// Token: 0x04001917 RID: 6423
		private int <<EMPTY_NAME>>;

		// Token: 0x04001918 RID: 6424
		private int <<EMPTY_NAME>>;
	}
}
