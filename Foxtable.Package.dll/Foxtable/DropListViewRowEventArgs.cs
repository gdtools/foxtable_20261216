using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200019C RID: 412
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DropListViewRowEventArgs : ControlEventArgs
	{
		// Token: 0x06001394 RID: 5012 RVA: 0x0007F05A File Offset: 0x0007D25A
		public DropListViewRowEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, int A_2, int A_3, Foxtable.WinForm.ListView A_4) : base(A_0, A_1)
		{
			this.oo.o_00Oo. = true;
			this.o___.0Oo0. = true;
			this.oo.o_00Oo. = A_3;
			this.o0o.0ooO0o. = A_2;
			this.oo.o_00Oo. = A_4;
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x0007F089 File Offset: 0x0007D289
		public int NewIndex
		{
			get
			{
				return this.oo.o_00Oo.;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x0007F091 File Offset: 0x0007D291
		public int OldIndex
		{
			get
			{
				return this.o0o.0ooO0o.;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x0007F099 File Offset: 0x0007D299
		public Foxtable.WinForm.ListView Source
		{
			get
			{
				return this.oo.o_00Oo.;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x0007F0A1 File Offset: 0x0007D2A1
		// (set) Token: 0x06001399 RID: 5017 RVA: 0x0007F0A9 File Offset: 0x0007D2A9
		public bool Delete
		{
			get
			{
				return this.oo.o_00Oo.;
			}
			set
			{
				this.oo.o_00Oo. = value;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x0007F0B2 File Offset: 0x0007D2B2
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x0007F0BA File Offset: 0x0007D2BA
		public bool Add
		{
			get
			{
				return this.o___.0Oo0.;
			}
			set
			{
				this.o___.0Oo0. = value;
			}
		}

		// Token: 0x040007B6 RID: 1974
		private int <<EMPTY_NAME>>;

		// Token: 0x040007B7 RID: 1975
		private int <<EMPTY_NAME>>;

		// Token: 0x040007B8 RID: 1976
		private Foxtable.WinForm.ListView <<EMPTY_NAME>>;

		// Token: 0x040007B9 RID: 1977
		private bool <<EMPTY_NAME>>;

		// Token: 0x040007BA RID: 1978
		private bool <<EMPTY_NAME>>;
	}
}
