using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002ED RID: 749
	[o_00__("0662")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeShowContextMenuEventArgs
	{
		// Token: 0x0600277D RID: 10109 RVA: 0x0010BD40 File Offset: 0x00109F40
		public BeforeShowContextMenuEventArgs(Table A_0, HitTypeEnum A_1)
		{
			this.o_.Oo_. = A_0;
			this.oO_O_O.0. = A_1;
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x0010BD56 File Offset: 0x00109F56
		public Table Table
		{
			get
			{
				return this.o_.Oo_.;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600277F RID: 10111 RVA: 0x0010BD5E File Offset: 0x00109F5E
		public HitTypeEnum HitType
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x0010BD66 File Offset: 0x00109F66
		// (set) Token: 0x06002781 RID: 10113 RVA: 0x0010BD6E File Offset: 0x00109F6E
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

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x0010BD77 File Offset: 0x00109F77
		// (set) Token: 0x06002783 RID: 10115 RVA: 0x0010BD7F File Offset: 0x00109F7F
		public ContextMenu ContextMenu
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002784 RID: 10116 RVA: 0x0010BD88 File Offset: 0x00109F88
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400105F RID: 4191
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001060 RID: 4192
		private HitTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001061 RID: 4193
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001062 RID: 4194
		private ContextMenu <<EMPTY_NAME>>;
	}
}
