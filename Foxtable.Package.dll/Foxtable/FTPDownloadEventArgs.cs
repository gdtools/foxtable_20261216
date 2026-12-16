using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020000AD RID: 173
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPDownloadEventArgs
	{
		// Token: 0x060006F5 RID: 1781 RVA: 0x00026FEE File Offset: 0x000251EE
		public FTPDownloadEventArgs(string A_0, DateTime A_1, string A_2)
		{
			this.oO0_0_._o__. = A_0;
			this.oO0_0_._o__. = A_1;
			this.OooOo__Oo_O_.0. = A_2;
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0002700B File Offset: 0x0002520B
		public string File
		{
			get
			{
				return this.oO0_0_._o__.;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00027013 File Offset: 0x00025213
		public DateTime ModifyTime
		{
			get
			{
				return this.oO0_0_._o__.;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0002701B File Offset: 0x0002521B
		public string FTPName
		{
			get
			{
				return this.OooOo__Oo_O_.0.;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00027023 File Offset: 0x00025223
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x0002702B File Offset: 0x0002522B
		public bool Cancel
		{
			get
			{
				return this.OOo._OO0O0.;
			}
			set
			{
				this.OOo._OO0O0. = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00027034 File Offset: 0x00025234
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0002703C File Offset: 0x0002523C
		public bool CancelAll
		{
			get
			{
				return this.Ooo___OO_0.o_O.;
			}
			set
			{
				this.Ooo___OO_0.o_O. = value;
			}
		}

		// Token: 0x040001F0 RID: 496
		private string <<EMPTY_NAME>>;

		// Token: 0x040001F1 RID: 497
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001F2 RID: 498
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001F3 RID: 499
		private string <<EMPTY_NAME>>;

		// Token: 0x040001F4 RID: 500
		private DateTime <<EMPTY_NAME>>;
	}
}
