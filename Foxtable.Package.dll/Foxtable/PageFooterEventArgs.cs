using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x0200044D RID: 1101
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PageFooterEventArgs : BuildEventArgs
	{
		// Token: 0x060048A5 RID: 18597 RVA: 0x001EA7D4 File Offset: 0x001E89D4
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

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x060048A6 RID: 18598 RVA: 0x001EA894 File Offset: 0x001E8A94
		public List<DataRow> PageRows
		{
			get
			{
				return this.O0__O.o.;
			}
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060048A7 RID: 18599 RVA: 0x001EA89C File Offset: 0x001E8A9C
		public List<DataRow> TotalRows
		{
			get
			{
				return this.o._O__o0o00o_O.;
			}
		}

		// Token: 0x04001DAC RID: 7596
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04001DAD RID: 7597
		private List<DataRow> <<EMPTY_NAME>>;
	}
}
