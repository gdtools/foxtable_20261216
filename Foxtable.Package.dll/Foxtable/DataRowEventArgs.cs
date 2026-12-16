using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000097 RID: 151
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataRowEventArgs
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x0001D569 File Offset: 0x0001B769
		public DataRowEventArgs(DataTable A_0, DataRow A_1)
		{
			this.O.0OooOOOoOo_O. = true;
			this.O_.oO0_0oOOOOO. = A_0;
			this.O_.oO0_0oOOOOO. = A_1;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001D586 File Offset: 0x0001B786
		public DataTable DataTable
		{
			get
			{
				return this.O_.oO0_0oOOOOO.;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001D58E File Offset: 0x0001B78E
		public DataRow DataRow
		{
			get
			{
				return this.O_.oO0_0oOOOOO.;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001D596 File Offset: 0x0001B796
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001D59E File Offset: 0x0001B79E
		public bool Cancel
		{
			get
			{
				return this.O_.oO0_0oOOOOO.;
			}
			set
			{
				this.O_.oO0_0oOOOOO. = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001D5A8 File Offset: 0x0001B7A8
		public Form Form
		{
			get
			{
				Form result;
				if (OO_00oOO.Tables.get_Contains(this.DataTable.Name))
				{
					result = OO_00oOO.Tables[this.DataTable.Name].Form;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		public bool Continue
		{
			get
			{
				return this.O.0OooOOOoOo_O.;
			}
			set
			{
				this.O.0OooOOOoOo_O. = value;
			}
		}

		// Token: 0x0400014B RID: 331
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400014C RID: 332
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400014D RID: 333
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400014E RID: 334
		private bool <<EMPTY_NAME>>;
	}
}
