using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200045D RID: 1117
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupFooterEventArgs : BuildEventArgs
	{
		// Token: 0x06004B54 RID: 19284 RVA: 0x00221664 File Offset: 0x0021F864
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

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06004B55 RID: 19285 RVA: 0x00221734 File Offset: 0x0021F934
		public string TableName
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06004B56 RID: 19286 RVA: 0x0022173C File Offset: 0x0021F93C
		public string ColumnName
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06004B57 RID: 19287 RVA: 0x00221744 File Offset: 0x0021F944
		public List<DataRow> GroupRows
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06004B58 RID: 19288 RVA: 0x0022174C File Offset: 0x0021F94C
		public List<DataRow> TotalRows
		{
			get
			{
				return this.oOO.Oo0__.;
			}
		}

		// Token: 0x04001E93 RID: 7827
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E94 RID: 7828
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E95 RID: 7829
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04001E96 RID: 7830
		private List<DataRow> <<EMPTY_NAME>>;
	}
}
