using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	/// <summary>
	/// 程序菜单
	/// </summary>
	// Token: 0x02000024 RID: 36
	[ComVisible(true)]
	public class ApplicationMenu : RibbonItem
	{
		// Token: 0x0600011C RID: 284 RVA: 0x0000387A File Offset: 0x00001A7A
		internal ApplicationMenu(RibbonApplicationMenu A_0) : base(A_0)
		{
			this.o_._0o0O__0000. = A_0;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000388A File Offset: 0x00001A8A
		public ApplicationMenu()
		{
			this.o_._0o0O__0000. = new RibbonApplicationMenu();
			this.o_0O.O_ooo_O0. = this.o_._0o0O__0000.;
		}

		/// <summary>
		/// 标题
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000038A9 File Offset: 0x00001AA9
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000038B6 File Offset: 0x00001AB6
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
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000038C4 File Offset: 0x00001AC4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000038DA File Offset: 0x00001ADA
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
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000038F1 File Offset: 0x00001AF1
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000038F8 File Offset: 0x00001AF8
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

		/// <summary>
		/// 返回程序菜单左侧的项目集合
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00003900 File Offset: 0x00001B00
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

		/// <summary>
		/// 返回程序菜单右侧的项目集合
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003926 File Offset: 0x00001B26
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

		/// <summary>
		/// 返回程序菜单底部的项目集合
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000394C File Offset: 0x00001B4C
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
