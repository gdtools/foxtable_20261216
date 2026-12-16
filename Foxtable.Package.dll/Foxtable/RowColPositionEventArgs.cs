using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FB RID: 763
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowColPositionEventArgs
	{
		// Token: 0x060027FE RID: 10238 RVA: 0x0010C993 File Offset: 0x0010AB93
		public RowColPositionEventArgs(Table A_0, int A_1)
		{
			this.oOO_O.__. = A_0;
			this.oOO_O.__. = A_1;
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x0010C9A9 File Offset: 0x0010ABA9
		public Table Table
		{
			get
			{
				return this.oOO_O.__.;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06002800 RID: 10240 RVA: 0x0010C9B1 File Offset: 0x0010ABB1
		public int Position
		{
			get
			{
				return this.oOO_O.__.;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x0010C9B9 File Offset: 0x0010ABB9
		// (set) Token: 0x06002802 RID: 10242 RVA: 0x0010C9C1 File Offset: 0x0010ABC1
		public bool Cancel
		{
			get
			{
				return this.o0oO__.0.;
			}
			set
			{
				this.o0oO__.0. = value;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x0010C9CA File Offset: 0x0010ABCA
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400109B RID: 4251
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400109C RID: 4252
		private int <<EMPTY_NAME>>;

		// Token: 0x0400109D RID: 4253
		private bool <<EMPTY_NAME>>;
	}
}
