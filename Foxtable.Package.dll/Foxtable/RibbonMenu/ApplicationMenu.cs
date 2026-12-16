using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000024 RID: 36
	[ComVisible(true)]
	public class ApplicationMenu : RibbonItem
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00003862 File Offset: 0x00001A62
		internal ApplicationMenu(RibbonApplicationMenu A_0) : base(A_0)
		{
			this.o_._0o0O__0000. = A_0;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00003872 File Offset: 0x00001A72
		public ApplicationMenu()
		{
			this.o_._0o0O__0000. = new RibbonApplicationMenu();
			this.o_0O.O_ooo_O0. = this.o_._0o0O__0000.;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003891 File Offset: 0x00001A91
		// (set) Token: 0x0600011F RID: 287 RVA: 0x0000389E File Offset: 0x00001A9E
		public string Text
		{
			get
			{
				return this.o_._0o0O__0000..Text;
			}
			set
			{
				this.o_._0o0O__0000..Text = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000038AC File Offset: 0x00001AAC
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000038C2 File Offset: 0x00001AC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int DropdownWidth
		{
			get
			{
				return Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu.DropDownWidth;
			}
			set
			{
				Main.O0.oOO00..oOo_Oo.0Oooo.().ApplicationMenu.DropDownWidth = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000038D9 File Offset: 0x00001AD9
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000038E0 File Offset: 0x00001AE0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int RecentFiles
		{
			get
			{
				return O00O0_oo_.OO_0.0o.;
			}
			set
			{
				O00O0_oo_.OO_0.0o. = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000038E8 File Offset: 0x00001AE8
		public RibbonItemCollection LeftItems
		{
			get
			{
				if (this.o_._0o0O__0000. == null)
				{
					this.o_._0o0O__0000. = new RibbonItemCollection(this.o_._0o0O__0000..LeftPaneItems);
				}
				return this.o_._0o0O__0000.;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000390E File Offset: 0x00001B0E
		public RibbonItemCollection RightItems
		{
			get
			{
				if (this.o__oO._O. == null)
				{
					this.o__oO._O. = new RibbonItemCollection(this.o_._0o0O__0000..RightPaneItems);
				}
				return this.o__oO._O.;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00003934 File Offset: 0x00001B34
		public RibbonItemCollection BottomItems
		{
			get
			{
				if (this.ooO__oO.o. == null)
				{
					this.ooO__oO.o. = new RibbonItemCollection(this.o_._0o0O__0000..BottomPaneItems);
				}
				return this.ooO__oO.o.;
			}
		}

		// Token: 0x04000038 RID: 56
		private RibbonApplicationMenu <<EMPTY_NAME>>;

		// Token: 0x04000039 RID: 57
		private RibbonItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400003A RID: 58
		private RibbonItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400003B RID: 59
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
