using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200045E RID: 1118
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupHeaderEventArgs : BuildEventArgs
	{
		// Token: 0x06004B59 RID: 19289 RVA: 0x00221754 File Offset: 0x0021F954
		public GroupHeaderEventArgs(Book A_0, string A_1, string A_2, DataRow A_3, bool A_4) : base(A_0)
		{
			this.oo_.0oOO_o. = A_1;
			this.oOO.Oo0__. = A_2;
			this.oo00.__OO. = A_3;
			this.oo_.0oOO_o. = A_4;
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06004B5A RID: 19290 RVA: 0x0022177B File Offset: 0x0021F97B
		public string TableName
		{
			get
			{
				return this.oo_.0oOO_o.;
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06004B5B RID: 19291 RVA: 0x00221783 File Offset: 0x0021F983
		public string ColumnName
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06004B5C RID: 19292 RVA: 0x0022178B File Offset: 0x0021F98B
		public DataRow DataRow
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06004B5D RID: 19293 RVA: 0x00221793 File Offset: 0x0021F993
		public bool NewPage
		{
			get
			{
				return this.oo_.0oOO_o.;
			}
		}

		// Token: 0x04001E97 RID: 7831
		private Book <<EMPTY_NAME>>;

		// Token: 0x04001E98 RID: 7832
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E99 RID: 7833
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E9A RID: 7834
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001E9B RID: 7835
		private bool <<EMPTY_NAME>>;
	}
}
