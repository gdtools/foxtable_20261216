using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x020002E7 RID: 743
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DetailEventArgs : BuildEventArgs
	{
		// Token: 0x06002755 RID: 10069 RVA: 0x0010BAEB File Offset: 0x00109CEB
		public DetailEventArgs(Book A_0, string A_1, DataRow A_2) : base(A_0)
		{
			this.o_oOo0o.O00oO. = A_1;
			this.o_oOo0o.O00oO. = A_2;
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x0010BB02 File Offset: 0x00109D02
		public DataRow DataRow
		{
			get
			{
				return this.o_oOo0o.O00oO.;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x0010BB0A File Offset: 0x00109D0A
		public string Region
		{
			get
			{
				return this.o_oOo0o.O00oO.;
			}
		}

		// Token: 0x0400104C RID: 4172
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400104D RID: 4173
		private string <<EMPTY_NAME>>;
	}
}
