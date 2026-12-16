using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F0 RID: 752
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColEventArgs
	{
		// Token: 0x06002793 RID: 10131 RVA: 0x0010BE4C File Offset: 0x0010A04C
		public DataColEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, object A_3, object A_4)
		{
			if (A_3 == DBNull.Value)
			{
				A_3 = null;
			}
			if (A_4 == DBNull.Value)
			{
				A_4 = null;
			}
			this.ooo0ooOOOo_.O. = A_0;
			this.ooo0ooOOOo_.O. = A_1;
			this.ooo0ooOOOo_.O. = A_2;
			this.ooo0ooOOOo_.O. = RuntimeHelpers.GetObjectValue(A_3);
			this.O0.0. = RuntimeHelpers.GetObjectValue(A_4);
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0010BEA6 File Offset: 0x0010A0A6
		public DataTable DataTable
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002795 RID: 10133 RVA: 0x0010BEAE File Offset: 0x0010A0AE
		public DataRow DataRow
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002796 RID: 10134 RVA: 0x0010BEB6 File Offset: 0x0010A0B6
		public DataCol DataCol
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002797 RID: 10135 RVA: 0x0010BEBE File Offset: 0x0010A0BE
		// (set) Token: 0x06002798 RID: 10136 RVA: 0x0010BEC6 File Offset: 0x0010A0C6
		public object NewValue
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
			set
			{
				this.ooo0ooOOOo_.O. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002799 RID: 10137 RVA: 0x0010BED4 File Offset: 0x0010A0D4
		public object OldValue
		{
			get
			{
				return this.O0.0.;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x0010BEDC File Offset: 0x0010A0DC
		// (set) Token: 0x0600279B RID: 10139 RVA: 0x0010BEE4 File Offset: 0x0010A0E4
		public bool Cancel
		{
			get
			{
				return this.ooo0ooOOOo_.O.;
			}
			set
			{
				this.ooo0ooOOOo_.O. = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x0010BEF0 File Offset: 0x0010A0F0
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

		// Token: 0x0400106C RID: 4204
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400106D RID: 4205
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400106E RID: 4206
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x0400106F RID: 4207
		private object <<EMPTY_NAME>>;

		// Token: 0x04001070 RID: 4208
		private object <<EMPTY_NAME>>;

		// Token: 0x04001071 RID: 4209
		private bool <<EMPTY_NAME>>;
	}
}
