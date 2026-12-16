using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200044B RID: 1099
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupFooterEventArgs : BuildEventArgs
	{
		// Token: 0x0600489B RID: 18587 RVA: 0x001EA69C File Offset: 0x001E889C
		public GroupFooterEventArgs(Book A_0, string A_1, string A_2, List<DataRow> A_3, List<DataRow> A_4) : base(A_0)
		{
			this.oo00.__OO. = new List<DataRow>();
			this.oOO.Oo0__. = new List<DataRow>();
			this.oo00.__OO. = A_1;
			this.oOO.Oo0__. = A_2;
			try
			{
				foreach (DataRow a_ in A_3)
				{
					this.oo00.__OO..Add(new DataRow(a_));
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (DataRow a_2 in A_4)
				{
					this.oOO.Oo0__..Add(new DataRow(a_2));
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x0600489C RID: 18588 RVA: 0x001EA76C File Offset: 0x001E896C
		public string TableName
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600489D RID: 18589 RVA: 0x001EA774 File Offset: 0x001E8974
		public string ColumnName
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600489E RID: 18590 RVA: 0x001EA77C File Offset: 0x001E897C
		public List<DataRow> GroupRows
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600489F RID: 18591 RVA: 0x001EA784 File Offset: 0x001E8984
		public List<DataRow> TotalRows
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x04001DA3 RID: 7587
		private string <<EMPTY_NAME>>;

		// Token: 0x04001DA4 RID: 7588
		private string <<EMPTY_NAME>>;

		// Token: 0x04001DA5 RID: 7589
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04001DA6 RID: 7590
		private List<DataRow> <<EMPTY_NAME>>;
	}
}
