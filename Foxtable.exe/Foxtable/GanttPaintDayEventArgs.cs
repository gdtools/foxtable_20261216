using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000163 RID: 355
	public class GanttPaintDayEventArgs : ControlEventArgs
	{
		// Token: 0x060010C6 RID: 4294 RVA: 0x0007E593 File Offset: 0x0007C793
		public GanttPaintDayEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, PaintDayEventArgs A_2) : base(A_0, A_1)
		{
			this.oo__0_._0__o. = A_2;
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0007E5A4 File Offset: 0x0007C7A4
		public Task Task
		{
			get
			{
				return (Task)this.oo__0_._0__o..Task;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0007E5B6 File Offset: 0x0007C7B6
		public DateTime Date
		{
			get
			{
				return this.oo__0_._0__o..Date;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0007E5C3 File Offset: 0x0007C7C3
		public DateTime DateTime
		{
			get
			{
				return this.oo__0_._0__o..DateTime;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x0007E5D0 File Offset: 0x0007C7D0
		public Color BackColor
		{
			set
			{
				this.oo__0_._0__o..BackColor = value;
			}
		}

		// Token: 0x0400067B RID: 1659
		private PaintDayEventArgs <<EMPTY_NAME>>;
	}
}
