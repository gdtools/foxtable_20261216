using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200023E RID: 574
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("2638")]
	public class BeforeAddFileEventArgs
	{
		// Token: 0x06001AE0 RID: 6880 RVA: 0x000AC932 File Offset: 0x000AAB32
		public BeforeAddFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2)
		{
			this.O0oO.o. = A_0;
			this.O_.O0O0O. = A_1;
			this.O_.O0O0O. = A_2;
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000AC94F File Offset: 0x000AAB4F
		public BeforeAddFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, bool A_3)
		{
			this.O0oO.o. = A_0;
			this.O_.O0O0O. = A_1;
			this.O_.O0O0O. = A_2;
			this.o._ooOo_0o. = A_3;
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x000AC974 File Offset: 0x000AAB74
		public DataTable DataTable
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x000AC97C File Offset: 0x000AAB7C
		public DataRow DataRow
		{
			get
			{
				return this.O_.O0O0O.;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000AC984 File Offset: 0x000AAB84
		public DataCol DataCol
		{
			get
			{
				return this.O_.O0O0O.;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x000AC98C File Offset: 0x000AAB8C
		// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x000AC994 File Offset: 0x000AAB94
		public string Path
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

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x000AC99D File Offset: 0x000AAB9D
		public bool IsDir
		{
			get
			{
				return this.o._ooOo_0o.;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000AC9A5 File Offset: 0x000AABA5
		// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x000AC9AD File Offset: 0x000AABAD
		public bool Cancel
		{
			get
			{
				return this.O_.O0O0O.;
			}
			set
			{
				this.O_.O0O0O. = value;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000AC9B8 File Offset: 0x000AABB8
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

		// Token: 0x04000B5C RID: 2908
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000B5D RID: 2909
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000B5E RID: 2910
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000B5F RID: 2911
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B60 RID: 2912
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B61 RID: 2913
		private bool <<EMPTY_NAME>>;
	}
}
