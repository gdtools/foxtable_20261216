using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x020002F6 RID: 758
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DetailEventArgs : BuildEventArgs
	{
		// Token: 0x06002974 RID: 10612 RVA: 0x0012AF8F File Offset: 0x0012918F
		public DetailEventArgs(Book A_0, string A_1, DataRow A_2) : base(A_0)
		{
			this.o_oOo0o.O00oO. = A_1;
			this.o_oOo0o.O00oO. = A_2;
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x0012AFA6 File Offset: 0x001291A6
		public DataRow DataRow
		{
			get
			{
				return this.o_oOo0o.O00oO.;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002976 RID: 10614 RVA: 0x0012AFAE File Offset: 0x001291AE
		public string Region
		{
			get
			{
				return this.o_oOo0o.O00oO.;
			}
		}

		// Token: 0x0400111C RID: 4380
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400111D RID: 4381
		private string <<EMPTY_NAME>>;
	}
}
