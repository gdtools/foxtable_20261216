using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000034 RID: 52
	[o_00__("3088")]
	[ComVisible(true)]
	public class TabGroup
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00004BE1 File Offset: 0x00002DE1
		public TabGroup(RibbonContextualTabGroup A_0)
		{
			this.oOoo.oO__OO_O. = A_0;
			this.oOoo.oO__OO_O. = new RibbonTabCollection(this.oOoo.oO__OO_O..Tabs);
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00004C06 File Offset: 0x00002E06
		internal RibbonContextualTabGroup RibbonTabGroup
		{
			get
			{
				return this.oOoo.oO__OO_O.;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00004C10 File Offset: 0x00002E10
		public TabGroup(string A_0)
		{
			this.oOoo.oO__OO_O. = new RibbonContextualTabGroup();
			this.oOoo.oO__OO_O..Name = A_0;
			this.oOoo.oO__OO_O..Text = A_0;
			this.oOoo.oO__OO_O. = new RibbonTabCollection(this.oOoo.oO__OO_O..Tabs);
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00004C5C File Offset: 0x00002E5C
		public RibbonTabCollection RibbonTabs
		{
			get
			{
				return this.oOoo.oO__OO_O.;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00004C64 File Offset: 0x00002E64
		public string Name
		{
			get
			{
				return this.oOoo.oO__OO_O..Name;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00004C71 File Offset: 0x00002E71
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00004C7E File Offset: 0x00002E7E
		public string Text
		{
			get
			{
				return this.oOoo.oO__OO_O..Text;
			}
			set
			{
				this.oOoo.oO__OO_O..Text = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00004C8C File Offset: 0x00002E8C
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00004C99 File Offset: 0x00002E99
		public ContextualTabColor Color
		{
			get
			{
				return this.oOoo.oO__OO_O..Color;
			}
			set
			{
				this.oOoo.oO__OO_O..Color = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00004CA7 File Offset: 0x00002EA7
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00004CB4 File Offset: 0x00002EB4
		public Color ForeColor
		{
			get
			{
				return this.oOoo.oO__OO_O..ForeColor;
			}
			set
			{
				this.oOoo.oO__OO_O..ForeColor = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00004CC2 File Offset: 0x00002EC2
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00004CCF File Offset: 0x00002ECF
		public string ToolTip
		{
			get
			{
				return this.oOoo.oO__OO_O..ToolTip;
			}
			set
			{
				this.oOoo.oO__OO_O..ToolTip = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00004CDD File Offset: 0x00002EDD
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00004CEA File Offset: 0x00002EEA
		public bool Visible
		{
			get
			{
				return this.oOoo.oO__OO_O..Visible;
			}
			set
			{
				this.oOoo.oO__OO_O..Visible = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00004CF8 File Offset: 0x00002EF8
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00004D05 File Offset: 0x00002F05
		public bool Clickable
		{
			get
			{
				return this.oOoo.oO__OO_O..Clickable;
			}
			set
			{
				this.oOoo.oO__OO_O..Clickable = value;
			}
		}

		// Token: 0x04000055 RID: 85
		private RibbonContextualTabGroup <<EMPTY_NAME>>;

		// Token: 0x04000056 RID: 86
		private RibbonTabCollection <<EMPTY_NAME>>;
	}
}
