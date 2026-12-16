using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000175 RID: 373
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class StripItemEventArgs
	{
		// Token: 0x06001167 RID: 4455 RVA: 0x0006C098 File Offset: 0x0006A298
		public StripItemEventArgs(ToolStrip A_0, ToolStripItem A_1, ToolStripItem A_2, Foxtable.WinForm.Form A_3)
		{
			this.O_o.oO_o_o. = A_0;
			this.O_o.oO_o_o. = A_1;
			this.O_.0o_O0Oo0_oo. = A_2;
			this.O_o.oO_o_o. = A_3;
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x0006C0BD File Offset: 0x0006A2BD
		public Strip Strip
		{
			get
			{
				return new Strip(this.O_o.oO_o_o., this.O_o.oO_o_o.);
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0006C0D0 File Offset: 0x0006A2D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem ParentItem
		{
			get
			{
				StripItem result;
				if (this.O_.0o_O0Oo0_oo. == null)
				{
					result = null;
				}
				else
				{
					result = new StripItem(this.O_.0o_O0Oo0_oo., this.O_o.oO_o_o.);
				}
				return result;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x0006C0FC File Offset: 0x0006A2FC
		public StripItem StripItem
		{
			get
			{
				return new StripItem(this.O_o.oO_o_o., this.O_o.oO_o_o.);
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0006C10F File Offset: 0x0006A30F
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.O_o.oO_o_o.;
			}
		}

		// Token: 0x04000692 RID: 1682
		private ToolStrip <<EMPTY_NAME>>;

		// Token: 0x04000693 RID: 1683
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x04000694 RID: 1684
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x04000695 RID: 1685
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
