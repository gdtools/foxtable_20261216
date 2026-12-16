using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200044C RID: 1100
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupHeaderEventArgs : BuildEventArgs
	{
		// Token: 0x060048A0 RID: 18592 RVA: 0x001EA78C File Offset: 0x001E898C
		public GroupHeaderEventArgs(Book A_0, string A_1, string A_2, DataRow A_3, bool A_4) : base(A_0)
		{
			this.oo_.0oOO_o. = A_1;
			this.oOO.Oo0__. = A_2;
			this.oo00.__OO. = A_3;
			this.oo_.0oOO_o. = A_4;
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x060048A1 RID: 18593 RVA: 0x001EA7B3 File Offset: 0x001E89B3
		public string TableName
		{
			get
			{
				return this.oo_.0oOO_o.;
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x060048A2 RID: 18594 RVA: 0x001EA7BB File Offset: 0x001E89BB
		public string ColumnName
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x060048A3 RID: 18595 RVA: 0x001EA7C3 File Offset: 0x001E89C3
		public DataRow DataRow
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x060048A4 RID: 18596 RVA: 0x001EA7CB File Offset: 0x001E89CB
		public bool NewPage
		{
			get
			{
				return this.oo_.0oOO_o.;
			}
		}

		// Token: 0x04001DA7 RID: 7591
		private Book <<EMPTY_NAME>>;

		// Token: 0x04001DA8 RID: 7592
		private string <<EMPTY_NAME>>;

		// Token: 0x04001DA9 RID: 7593
		private string <<EMPTY_NAME>>;

		// Token: 0x04001DAA RID: 7594
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001DAB RID: 7595
		private bool <<EMPTY_NAME>>;
	}
}
