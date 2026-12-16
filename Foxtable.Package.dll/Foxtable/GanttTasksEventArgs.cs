using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C1.Win.C1GanttView;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000154 RID: 340
	public class GanttTasksEventArgs : ControlEventArgs
	{
		// Token: 0x06000FB8 RID: 4024 RVA: 0x000690AD File Offset: 0x000672AD
		public GanttTasksEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, CancelTasksArgs A_2) : base(A_0, A_1)
		{
			this.Oo.O__O0O_OO. = A_2;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x000690C0 File Offset: 0x000672C0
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

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00069106 File Offset: 0x00067306
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x00069113 File Offset: 0x00067313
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

		// Token: 0x04000605 RID: 1541
		private CancelTasksArgs <<EMPTY_NAME>>;
	}
}
