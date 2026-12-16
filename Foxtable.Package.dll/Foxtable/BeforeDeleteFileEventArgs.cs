using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020000A9 RID: 169
	[o_00__("2716")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeDeleteFileEventArgs
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x00026DC4 File Offset: 0x00024FC4
		public BeforeDeleteFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, string A_3)
		{
			this.o_.0OO0. = false;
			if (A_3 == DBNull.Value)
			{
				A_3 = null;
			}
			this.oO0_o._O. = A_0;
			this.oO0_o._O. = A_1;
			this.oO0_o._O. = A_2;
			this.OoOOoO0o__.O. = A_3;
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00026DFC File Offset: 0x00024FFC
		public DataTable DataTable
		{
			get
			{
				return this.oO0_o._O.;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00026E04 File Offset: 0x00025004
		public DataRow DataRow
		{
			get
			{
				return this.oO0_o._O.;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00026E0C File Offset: 0x0002500C
		public DataCol DataCol
		{
			get
			{
				return this.oO0_o._O.;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00026E14 File Offset: 0x00025014
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x00026E1C File Offset: 0x0002501C
		public string FileName
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
			set
			{
				this.OoOOoO0o__.O. = value;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00026E25 File Offset: 0x00025025
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x00026E2D File Offset: 0x0002502D
		public bool Cancel
		{
			get
			{
				return this.oO0_o._O.;
			}
			set
			{
				this.oO0_o._O. = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00026E36 File Offset: 0x00025036
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x00026E3E File Offset: 0x0002503E
		public bool DeleteLocalFile
		{
			get
			{
				return this.oO_.0.;
			}
			set
			{
				this.o_.0OO0. = true;
				this.oO_.0. = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00026E4E File Offset: 0x0002504E
		internal bool HaveSetDeleteMode
		{
			get
			{
				return this.o_.0OO0.;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00026E58 File Offset: 0x00025058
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

		// Token: 0x040001DE RID: 478
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040001DF RID: 479
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x040001E0 RID: 480
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x040001E1 RID: 481
		private string <<EMPTY_NAME>>;

		// Token: 0x040001E2 RID: 482
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001E3 RID: 483
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001E4 RID: 484
		private bool <<EMPTY_NAME>>;
	}
}
