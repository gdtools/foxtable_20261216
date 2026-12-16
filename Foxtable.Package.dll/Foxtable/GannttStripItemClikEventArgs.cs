using System;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200014B RID: 331
	public class GannttStripItemClikEventArgs : ControlEventArgs
	{
		// Token: 0x06000F86 RID: 3974 RVA: 0x00068DBF File Offset: 0x00066FBF
		public GannttStripItemClikEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ToolStripItemClickedEventArgs A_2) : base(A_0, A_1)
		{
			this.oO.oO_0Oo. = A_2;
			this.oo__0_._0__o. = (GanttView)A_0;
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00068DDC File Offset: 0x00066FDC
		public GanttView GanttView
		{
			get
			{
				return this.oo__0_._0__o.;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x00068DE4 File Offset: 0x00066FE4
		public StripItem StripItem
		{
			get
			{
				return new StripItem(this.oO.oO_0Oo..ClickedItem, base.Form);
			}
		}

		// Token: 0x040005F4 RID: 1524
		private ToolStripItemClickedEventArgs <<EMPTY_NAME>>;

		// Token: 0x040005F5 RID: 1525
		private GanttView <<EMPTY_NAME>>;
	}
}
