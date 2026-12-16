using System;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000160 RID: 352
	public class GanttTaskEventArgs : ControlEventArgs
	{
		// Token: 0x060010BA RID: 4282 RVA: 0x0007E4A3 File Offset: 0x0007C6A3
		public GanttTaskEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, CancelTaskArgs A_2) : base(A_0, A_1)
		{
			this.oOOOO0OooOO._. = A_2;
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		public Task Task
		{
			get
			{
				return (Task)this.oOOOO0OooOO._..Task;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x0007E4C6 File Offset: 0x0007C6C6
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x0007E4D3 File Offset: 0x0007C6D3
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

		// Token: 0x04000678 RID: 1656
		private CancelTaskArgs <<EMPTY_NAME>>;
	}
}
