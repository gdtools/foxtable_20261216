using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000161 RID: 353
	public class GanttTasksEventArgs : ControlEventArgs
	{
		// Token: 0x060010BE RID: 4286 RVA: 0x0007E4E1 File Offset: 0x0007C6E1
		public GanttTasksEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, CancelTasksArgs A_2) : base(A_0, A_1)
		{
			this.Oo.O__O0O_OO. = A_2;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0007E4F4 File Offset: 0x0007C6F4
		public List<Task> Tasks
		{
			get
			{
				List<Task> list = new List<Task>();
				foreach (BaseTask baseTask in this.Oo.O__O0O_OO..Tasks)
				{
					if (baseTask is Task)
					{
						list.Add((Task)baseTask);
					}
				}
				return list;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0007E53A File Offset: 0x0007C73A
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0007E547 File Offset: 0x0007C747
		public virtual bool Cancel
		{
			get
			{
				return this.Oo.O__O0O_OO..Cancel;
			}
			set
			{
				this.Oo.O__O0O_OO..Cancel = true;
			}
		}

		// Token: 0x04000679 RID: 1657
		private CancelTasksArgs <<EMPTY_NAME>>;
	}
}
