using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001A9 RID: 425
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DropListViewRowEventArgs : ControlEventArgs
	{
		// Token: 0x060014E3 RID: 5347 RVA: 0x00097482 File Offset: 0x00095682
		public DropListViewRowEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, int A_2, int A_3, Foxtable.WinForm.ListView A_4) : base(A_0, A_1)
		{
			this.oo.o_00Oo. = true;
			this.o___.0Oo0. = true;
			this.oo.o_00Oo. = A_3;
			this.o0o.0ooO0o. = A_2;
			this.oo.o_00Oo. = A_4;
		}

		/// <summary>
		/// 新位置，将在此处接收拖动过来的行
		/// </summary>
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x000974B1 File Offset: 0x000956B1
		public int NewIndex
		{
			get
			{
				return this.oo.o_00Oo.;
			}
		}

		/// <summary>
		/// 拖动过来的行的原位置
		/// </summary>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x000974B9 File Offset: 0x000956B9
		public int OldIndex
		{
			get
			{
				return this.o0o.0ooO0o.;
			}
		}

		/// <summary>
		/// 回拖动过来的行原来所属的ListView
		/// </summary>
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x000974C1 File Offset: 0x000956C1
		public Foxtable.WinForm.ListView Source
		{
			get
			{
				return this.oo.o_00Oo.;
			}
		}

		/// <summary>
		/// 是否从原来的ListView删除拖动过来的行
		/// </summary>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x000974C9 File Offset: 0x000956C9
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x000974D1 File Offset: 0x000956D1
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

		/// <summary>
		/// 是否接收拖动过来的行
		/// </summary>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x000974DA File Offset: 0x000956DA
		// (set) Token: 0x060014EA RID: 5354 RVA: 0x000974E2 File Offset: 0x000956E2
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

		// Token: 0x04000843 RID: 2115
		private int <<EMPTY_NAME>>;

		// Token: 0x04000844 RID: 2116
		private int <<EMPTY_NAME>>;

		// Token: 0x04000845 RID: 2117
		private Foxtable.WinForm.ListView <<EMPTY_NAME>>;

		// Token: 0x04000846 RID: 2118
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000847 RID: 2119
		private bool <<EMPTY_NAME>>;
	}
}
