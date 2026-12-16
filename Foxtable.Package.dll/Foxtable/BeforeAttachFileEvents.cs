using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200023F RID: 575
	[o_00__("2209")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeAttachFileEvents
	{
		// Token: 0x06001AEB RID: 6891 RVA: 0x000AC9FC File Offset: 0x000AABFC
		public BeforeAttachFileEvents(DataTable A_0, DataRow A_1, DataCol A_2, string A_3, string A_4, string A_5)
		{
			if (A_4 == DBNull.Value)
			{
				A_4 = null;
			}
			this.O0oO.o. = A_0;
			this.O0oO.o. = A_1;
			this.O0oO.o. = A_2;
			this.o._ooOo_0o. = A_5;
			this.O0oO.o. = A_4;
			this.Oo_0O0.oOoOO_. = A_3;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000ACA48 File Offset: 0x000AAC48
		public DataTable DataTable
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x000ACA50 File Offset: 0x000AAC50
		public DataRow DataRow
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000ACA58 File Offset: 0x000AAC58
		public DataCol DataCol
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001AEF RID: 6895 RVA: 0x000ACA60 File Offset: 0x000AAC60
		// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x000ACA68 File Offset: 0x000AAC68
		public string SubFolder
		{
			get
			{
				return this.o._ooOo_0o.;
			}
			set
			{
				this.o._ooOo_0o. = value;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x000ACA71 File Offset: 0x000AAC71
		public string SourceFolder
		{
			get
			{
				return this.Oo_0O0.oOoOO_.;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000ACA79 File Offset: 0x000AAC79
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x000ACA81 File Offset: 0x000AAC81
		public string FileName
		{
			get
			{
				return this.O0oO.o.;
			}
			set
			{
				this.O0oO.o. = value;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000ACA8A File Offset: 0x000AAC8A
		// (set) Token: 0x06001AF5 RID: 6901 RVA: 0x000ACA92 File Offset: 0x000AAC92
		public bool Cancel
		{
			get
			{
				return this.O0oO.o.;
			}
			set
			{
				this.O0oO.o. = value;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x000ACA9C File Offset: 0x000AAC9C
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

		// Token: 0x04000B62 RID: 2914
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000B63 RID: 2915
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000B64 RID: 2916
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000B65 RID: 2917
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B66 RID: 2918
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B67 RID: 2919
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B68 RID: 2920
		private bool <<EMPTY_NAME>>;
	}
}
