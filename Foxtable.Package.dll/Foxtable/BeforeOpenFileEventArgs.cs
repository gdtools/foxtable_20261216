using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000241 RID: 577
	[o_00__("2637")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeOpenFileEventArgs
	{
		// Token: 0x06001AFC RID: 6908 RVA: 0x000ACB0A File Offset: 0x000AAD0A
		public BeforeOpenFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, string A_3, bool A_4)
		{
			if (A_3 == DBNull.Value)
			{
				A_3 = null;
			}
			this.oO_O_O.0. = A_0;
			this.oO_O_O.0. = A_1;
			this.oO_O_O.0. = A_2;
			this.oO_O_O.0. = A_3;
			this.o.oOooooo. = A_4;
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000ACB43 File Offset: 0x000AAD43
		public DataTable DataTable
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x000ACB4B File Offset: 0x000AAD4B
		public DataRow DataRow
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x000ACB53 File Offset: 0x000AAD53
		public DataCol DataCol
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000ACB5B File Offset: 0x000AAD5B
		// (set) Token: 0x06001B01 RID: 6913 RVA: 0x000ACB63 File Offset: 0x000AAD63
		public string FileName
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000ACB6C File Offset: 0x000AAD6C
		// (set) Token: 0x06001B03 RID: 6915 RVA: 0x000ACB74 File Offset: 0x000AAD74
		public bool Cancel
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000ACB7D File Offset: 0x000AAD7D
		// (set) Token: 0x06001B05 RID: 6917 RVA: 0x000ACB85 File Offset: 0x000AAD85
		public bool AutoUpdate
		{
			get
			{
				return this.o.oOooooo.;
			}
			set
			{
				this.o.oOooooo. = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x000ACB90 File Offset: 0x000AAD90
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

		// Token: 0x04000B6B RID: 2923
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000B6C RID: 2924
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000B6D RID: 2925
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000B6E RID: 2926
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B6F RID: 2927
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B70 RID: 2928
		private bool <<EMPTY_NAME>>;
	}
}
