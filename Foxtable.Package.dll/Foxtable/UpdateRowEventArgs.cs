using System;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;

namespace Foxtable
{
	// Token: 0x02000096 RID: 150
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UpdateRowEventArgs : DataRowEventArgs
	{
		// Token: 0x0600058D RID: 1421 RVA: 0x0001D4BF File Offset: 0x0001B6BF
		public UpdateRowEventArgs(DataTable A_0, DataRow A_1, OleDbRowUpdatedEventArgs A_2) : base(A_0, A_1)
		{
			this.oOoo0oOOo_._Oo. = A_2;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001D4D0 File Offset: 0x0001B6D0
		public UpdateRowEventArgs(DataTable A_0, DataRow A_1, int A_2, int A_3) : base(A_0, A_1)
		{
			this.oOoo0oOOo_._Oo. = A_2;
			this.oooOO00O00.000. = A_3;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001D4EC File Offset: 0x0001B6EC
		public int StatementType
		{
			get
			{
				int result;
				if (this.oOoo0oOOo_._Oo. != null)
				{
					switch (this.oOoo0oOOo_._Oo..StatementType)
					{
					case System.Data.StatementType.Insert:
						result = 0;
						break;
					case System.Data.StatementType.Update:
						result = 1;
						break;
					case System.Data.StatementType.Delete:
						result = 2;
						break;
					}
				}
				else
				{
					result = this.oOoo0oOOo_._Oo.;
				}
				return result;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001D538 File Offset: 0x0001B738
		public bool Success
		{
			get
			{
				bool result;
				if (this.oOoo0oOOo_._Oo. != null)
				{
					result = (this.oOoo0oOOo_._Oo..RecordsAffected > 0);
				}
				else
				{
					result = (this.oooOO00O00.000. != 0);
				}
				return result;
			}
		}

		// Token: 0x04000148 RID: 328
		private OleDbRowUpdatedEventArgs <<EMPTY_NAME>>;

		// Token: 0x04000149 RID: 329
		private int <<EMPTY_NAME>>;

		// Token: 0x0400014A RID: 330
		private int <<EMPTY_NAME>>;
	}
}
