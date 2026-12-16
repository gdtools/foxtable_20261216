using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000153 RID: 339
	public class GanttTaskEventArgs : ControlEventArgs
	{
		// Token: 0x06000FB4 RID: 4020 RVA: 0x0006906F File Offset: 0x0006726F
		public GanttTaskEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, CancelTaskArgs A_2) : base(A_0, A_1)
		{
			this.oOOOO0OooOO._. = A_2;
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00069080 File Offset: 0x00067280
		public Task Task
		{
			get
			{
				return (Task)this.oOOOO0OooOO._..Task;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00069092 File Offset: 0x00067292
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0006909F File Offset: 0x0006729F
		public virtual bool Cancel
		{
			get
			{
				return this.oOOOO0OooOO._..Cancel;
			}
			set
			{
				this.oOOOO0OooOO._..Cancel = true;
			}
		}

		// Token: 0x04000604 RID: 1540
		private CancelTaskArgs <<EMPTY_NAME>>;
	}
}
