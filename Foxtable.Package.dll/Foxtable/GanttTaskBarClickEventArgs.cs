using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000157 RID: 343
	public class GanttTaskBarClickEventArgs : ControlEventArgs
	{
		// Token: 0x06000FC5 RID: 4037 RVA: 0x000691AA File Offset: 0x000673AA
		public GanttTaskBarClickEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, TaskBarClickEventArgs A_2) : base(A_0, A_1)
		{
			this.oo__0_._0__o. = A_2;
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000691BB File Offset: 0x000673BB
		public Task Task
		{
			get
			{
				return (Task)this.oo__0_._0__o..Task;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x000691CD File Offset: 0x000673CD
		public MouseButtons Button
		{
			get
			{
				return this.oo__0_._0__o..Button;
			}
		}

		// Token: 0x04000608 RID: 1544
		private TaskBarClickEventArgs <<EMPTY_NAME>>;
	}
}
