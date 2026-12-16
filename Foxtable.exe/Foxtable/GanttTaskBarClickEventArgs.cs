using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000164 RID: 356
	public class GanttTaskBarClickEventArgs : ControlEventArgs
	{
		// Token: 0x060010CB RID: 4299 RVA: 0x0007E5DE File Offset: 0x0007C7DE
		public GanttTaskBarClickEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, TaskBarClickEventArgs A_2) : base(A_0, A_1)
		{
			this.oo__0_._0__o. = A_2;
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0007E5EF File Offset: 0x0007C7EF
		public Task Task
		{
			get
			{
				return (Task)this.oo__0_._0__o..Task;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0007E601 File Offset: 0x0007C801
		public MouseButtons Button
		{
			get
			{
				return this.oo__0_._0__o..Button;
			}
		}

		// Token: 0x0400067C RID: 1660
		private TaskBarClickEventArgs <<EMPTY_NAME>>;
	}
}
