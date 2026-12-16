using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200045F RID: 1119
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PageFooterEventArgs : BuildEventArgs
	{
		// Token: 0x06004B5E RID: 19294 RVA: 0x0022179C File Offset: 0x0021F99C
		public PageFooterEventArgs(Book A_0, List<DataRow> A_1, List<DataRow> A_2) : base(A_0)
		{
			this.O0__O.o. = new List<DataRow>();
			this.o._O__o0o00o_O. = new List<DataRow>();
			try
			{
				foreach (DataRow a_ in A_1)
				{
					this.O0__O.o..Add(new DataRow(a_));
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (DataRow a_2 in A_2)
				{
					this.o._O__o0o00o_O..Add(new DataRow(a_2));
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06004B5F RID: 19295 RVA: 0x0022185C File Offset: 0x0021FA5C
		public List<DataRow> PageRows
		{
			get
			{
				return this.O0__O.o.;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06004B60 RID: 19296 RVA: 0x00221864 File Offset: 0x0021FA64
		public List<DataRow> TotalRows
		{
			get
			{
				return this.o._O__o0o00o_O.;
			}
		}

		// Token: 0x04001E9C RID: 7836
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04001E9D RID: 7837
		private List<DataRow> <<EMPTY_NAME>>;
	}
}
