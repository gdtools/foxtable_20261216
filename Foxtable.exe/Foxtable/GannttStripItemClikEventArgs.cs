using System;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000158 RID: 344
	public class GannttStripItemClikEventArgs : ControlEventArgs
	{
		// Token: 0x0600108C RID: 4236 RVA: 0x0007E1F3 File Offset: 0x0007C3F3
		public GannttStripItemClikEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ToolStripItemClickedEventArgs A_2) : base(A_0, A_1)
		{
			this.oO.oO_0Oo. = A_2;
			this.oo__0_._0__o. = (GanttView)A_0;
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0007E210 File Offset: 0x0007C410
		public GanttView GanttView
		{
			get
			{
				return this.oo__0_._0__o.;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0007E218 File Offset: 0x0007C418
		public StripItem StripItem
		{
			get
			{
				return new StripItem(this.oO.oO_0Oo..ClickedItem, base.Form);
			}
		}

		// Token: 0x04000668 RID: 1640
		private ToolStripItemClickedEventArgs <<EMPTY_NAME>>;

		// Token: 0x04000669 RID: 1641
		private GanttView <<EMPTY_NAME>>;
	}
}
