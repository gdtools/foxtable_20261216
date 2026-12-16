using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000156 RID: 342
	public class GanttPaintDayEventArgs : ControlEventArgs
	{
		// Token: 0x06000FC0 RID: 4032 RVA: 0x0006915F File Offset: 0x0006735F
		public GanttPaintDayEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, PaintDayEventArgs A_2) : base(A_0, A_1)
		{
			this.oo__0_._0__o. = A_2;
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x00069170 File Offset: 0x00067370
		public Task Task
		{
			get
			{
				return (Task)this.oo__0_._0__o..Task;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00069182 File Offset: 0x00067382
		public DateTime Date
		{
			get
			{
				return this.oo__0_._0__o..Date;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0006918F File Offset: 0x0006738F
		public DateTime DateTime
		{
			get
			{
				return this.oo__0_._0__o..DateTime;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0006919C File Offset: 0x0006739C
		public Color BackColor
		{
			set
			{
				this.oo__0_._0__o..BackColor = value;
			}
		}

		// Token: 0x04000607 RID: 1543
		private PaintDayEventArgs <<EMPTY_NAME>>;
	}
}
