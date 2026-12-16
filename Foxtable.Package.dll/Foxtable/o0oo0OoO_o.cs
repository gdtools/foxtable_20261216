using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000395 RID: 917
	internal class o0oo0OoO_o : GroupBox, O_00
	{
		// Token: 0x06003AAD RID: 15021 RVA: 0x00197548 File Offset: 0x00195748
		public o0oo0OoO_o()
		{
			base.MouseMove += this.oOO0Oo_._0_o.;
			base.MouseUp += this.o___O.__oOo0o.;
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x00197574 File Offset: 0x00195774
		public int <<EMPTY_NAME>>()
		{
			return this.o___O.__oOo0o.;
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x0019757C File Offset: 0x0019577C
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o___O.__oOo0o. = A_0;
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x00197585 File Offset: 0x00195785
		public int <<EMPTY_NAME>>()
		{
			return this.oOO._oo_.;
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x0019758D File Offset: 0x0019578D
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oOO._oo_. = A_0;
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x00197596 File Offset: 0x00195796
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x001975A4 File Offset: 0x001957A4
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x001975B1 File Offset: 0x001957B1
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				this.Refresh();
			}
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x001975C6 File Offset: 0x001957C6
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.Refresh();
		}

		// Token: 0x0400183D RID: 6205
		private int <<EMPTY_NAME>>;

		// Token: 0x0400183E RID: 6206
		private int <<EMPTY_NAME>>;
	}
}
