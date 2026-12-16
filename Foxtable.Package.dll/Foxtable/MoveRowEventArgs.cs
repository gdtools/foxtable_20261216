using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FA RID: 762
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MoveRowEventArgs
	{
		// Token: 0x060027F7 RID: 10231 RVA: 0x0010C940 File Offset: 0x0010AB40
		public MoveRowEventArgs(Table A_0, int A_1, int A_2)
		{
			this.oO0.__OO0__ooo. = A_0;
			this.oO0.__OO0__ooo. = A_1;
			this.ooO0o.000O___. = A_2;
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060027F8 RID: 10232 RVA: 0x0010C95D File Offset: 0x0010AB5D
		public Table Table
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x0010C965 File Offset: 0x0010AB65
		public int OldIndex
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x0010C96D File Offset: 0x0010AB6D
		public int NewIndex
		{
			get
			{
				return this.ooO0o.000O___.;
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x0010C975 File Offset: 0x0010AB75
		// (set) Token: 0x060027FC RID: 10236 RVA: 0x0010C97D File Offset: 0x0010AB7D
		public bool Cancel
		{
			get
			{
				return this.oO0.__OO0__ooo.;
			}
			set
			{
				this.oO0.__OO0__ooo. = value;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x0010C986 File Offset: 0x0010AB86
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001097 RID: 4247
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001098 RID: 4248
		private int <<EMPTY_NAME>>;

		// Token: 0x04001099 RID: 4249
		private int <<EMPTY_NAME>>;

		// Token: 0x0400109A RID: 4250
		private bool <<EMPTY_NAME>>;
	}
}
