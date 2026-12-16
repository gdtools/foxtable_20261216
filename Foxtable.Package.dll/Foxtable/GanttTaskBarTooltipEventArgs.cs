using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000155 RID: 341
	public class GanttTaskBarTooltipEventArgs : ControlEventArgs
	{
		// Token: 0x06000FBC RID: 4028 RVA: 0x00069121 File Offset: 0x00067321
		public GanttTaskBarTooltipEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, TaskBarTooltipEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOOO0OooOO._. = A_2;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00069132 File Offset: 0x00067332
		public Task Task
		{
			get
			{
				return (Task)this.oOOOO0OooOO._..Task;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x00069144 File Offset: 0x00067344
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x00069151 File Offset: 0x00067351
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

		// Token: 0x04000606 RID: 1542
		private TaskBarTooltipEventArgs <<EMPTY_NAME>>;
	}
}
