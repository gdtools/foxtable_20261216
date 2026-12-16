using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004DE RID: 1246
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0o_oooOO_ooO : Oo_O0_O_
	{
		// Token: 0x060051AC RID: 20908 RVA: 0x00245E5D File Offset: 0x0024405D
		public o0o_oooOO_ooO(DataTable A_0)
		{
			this.DataTable = A_0;
			this.AllowEdit = A_0.AllowEdit;
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x00245E78 File Offset: 0x00244078
		public void <<EMPTY_NAME>>()
		{
			this.oo.O00O_.();
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x00245E80 File Offset: 0x00244080
		public void <<EMPTY_NAME>>()
		{
			bool allowEdit = this.DataTable.AllowEdit;
			this.DataTable.AllowEdit = this.AllowEdit;
			this.AllowEdit = allowEdit;
		}

		// Token: 0x04002196 RID: 8598
		private DataTable DataTable;

		// Token: 0x04002197 RID: 8599
		private bool AllowEdit;
	}
}
