using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020000AC RID: 172
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPDeleteEventargs
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x00026F87 File Offset: 0x00025187
		public FTPDeleteEventargs(string A_0, bool A_1, DateTime A_2, string A_3)
		{
			this.OOo._OO0O0. = A_0;
			this.OOo._OO0O0. = A_1;
			this.OOo._OO0O0. = A_2;
			this.Ooo___OO_0.o_O. = A_3;
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x00026FAC File Offset: 0x000251AC
		public bool IsFolder
		{
			get
			{
				return this.OOo._OO0O0.;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x00026FB4 File Offset: 0x000251B4
		public string FileName
		{
			get
			{
				return this.OOo._OO0O0.;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00026FBC File Offset: 0x000251BC
		public DateTime ModifyTime
		{
			get
			{
				return this.OOo._OO0O0.;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00026FC4 File Offset: 0x000251C4
		public string FTPName
		{
			get
			{
				return this.Ooo___OO_0.o_O.;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00026FCC File Offset: 0x000251CC
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x00026FD4 File Offset: 0x000251D4
		public bool Cancel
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00026FDD File Offset: 0x000251DD
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00026FE5 File Offset: 0x000251E5
		public bool CancelAll
		{
			get
			{
				return this.o.O_OO_0OoOo.;
			}
			set
			{
				this.o.O_OO_0OoOo. = value;
			}
		}

		// Token: 0x040001EA RID: 490
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001EB RID: 491
		private string <<EMPTY_NAME>>;

		// Token: 0x040001EC RID: 492
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001ED RID: 493
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001EE RID: 494
		private string <<EMPTY_NAME>>;

		// Token: 0x040001EF RID: 495
		private DateTime <<EMPTY_NAME>>;
	}
}
