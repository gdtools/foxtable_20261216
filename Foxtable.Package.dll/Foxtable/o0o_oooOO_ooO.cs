using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004CB RID: 1227
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0o_oooOO_ooO : Oo_O0_O_
	{
		// Token: 0x06004EC2 RID: 20162 RVA: 0x0020A5D5 File Offset: 0x002087D5
		public o0o_oooOO_ooO(DataTable A_0)
		{
			this.DataTable = A_0;
			this.AllowEdit = A_0.AllowEdit;
		}

		// Token: 0x06004EC3 RID: 20163 RVA: 0x0020A5F0 File Offset: 0x002087F0
		public void <<EMPTY_NAME>>()
		{
			this.oo.O00O_.();
		}

		// Token: 0x06004EC4 RID: 20164 RVA: 0x0020A5F8 File Offset: 0x002087F8
		public void <<EMPTY_NAME>>()
		{
			bool allowEdit = this.DataTable.AllowEdit;
			this.DataTable.AllowEdit = this.AllowEdit;
			this.AllowEdit = allowEdit;
		}

		// Token: 0x040020A4 RID: 8356
		private DataTable DataTable;

		// Token: 0x040020A5 RID: 8357
		private bool AllowEdit;
	}
}
