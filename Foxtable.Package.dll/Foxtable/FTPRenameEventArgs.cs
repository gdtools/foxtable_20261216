using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020000AF RID: 175
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPRenameEventArgs
	{
		// Token: 0x06000702 RID: 1794 RVA: 0x000270B8 File Offset: 0x000252B8
		public FTPRenameEventArgs(string A_0, string A_1, bool A_2, DateTime A_3, string A_4)
		{
			this.Oo_O0O0_._. = A_0;
			this.O.0O0O0_OOOo. = A_1;
			this.oO0_0_._o__. = A_2;
			this.oO0_0_._o__. = A_3;
			this.oO_.oO_O. = A_4;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000270E5 File Offset: 0x000252E5
		public bool IsFolder
		{
			get
			{
				return this.oO0_0_._o__.;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000270ED File Offset: 0x000252ED
		public string NewName
		{
			get
			{
				return this.O.0O0O0_OOOo.;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x000270F5 File Offset: 0x000252F5
		public string OldName
		{
			get
			{
				return this.Oo_O0O0_._.;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000270FD File Offset: 0x000252FD
		public string FTPName
		{
			get
			{
				return this.oO_.oO_O.;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00027105 File Offset: 0x00025305
		public DateTime ModifyTime
		{
			get
			{
				return this.oO0_0_._o__.;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0002710D File Offset: 0x0002530D
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00027115 File Offset: 0x00025315
		public bool Cancel
		{
			get
			{
				return this.OooOo__Oo_O_.0.;
			}
			set
			{
				this.OooOo__Oo_O_.0. = value;
			}
		}

		// Token: 0x040001F8 RID: 504
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001F9 RID: 505
		private string <<EMPTY_NAME>>;

		// Token: 0x040001FA RID: 506
		private string <<EMPTY_NAME>>;

		// Token: 0x040001FB RID: 507
		private string <<EMPTY_NAME>>;

		// Token: 0x040001FC RID: 508
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001FD RID: 509
		private DateTime <<EMPTY_NAME>>;
	}
}
