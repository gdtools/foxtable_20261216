using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000162 RID: 354
	public class GanttTaskBarTooltipEventArgs : ControlEventArgs
	{
		// Token: 0x060010C2 RID: 4290 RVA: 0x0007E555 File Offset: 0x0007C755
		public GanttTaskBarTooltipEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, TaskBarTooltipEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOOO0OooOO._. = A_2;
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0007E566 File Offset: 0x0007C766
		public Task Task
		{
			get
			{
				return (Task)this.oOOOO0OooOO._..Task;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0007E578 File Offset: 0x0007C778
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0007E585 File Offset: 0x0007C785
		public string Tooltip
		{
			get
			{
				return this.oOOOO0OooOO._..Tooltip;
			}
			set
			{
				this.oOOOO0OooOO._..Tooltip = value;
			}
		}

		// Token: 0x0400067A RID: 1658
		private TaskBarTooltipEventArgs <<EMPTY_NAME>>;
	}
}
