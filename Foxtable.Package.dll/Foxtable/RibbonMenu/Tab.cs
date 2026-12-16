using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200001F RID: 31
	[ComVisible(true)]
	[o_00__("1085")]
	public class Tab
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00003626 File Offset: 0x00001826
		internal Tab(RibbonTab A_0)
		{
			this.oOoo.oO__OO_O. = A_0;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003635 File Offset: 0x00001835
		public Tab(string A_0)
		{
			this.oOoo.oO__OO_O. = new RibbonTab();
			this.oOoo.oO__OO_O..ID = A_0;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00003654 File Offset: 0x00001854
		public string Name
		{
			get
			{
				return this.oOoo.oO__OO_O..ID;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00003661 File Offset: 0x00001861
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000366E File Offset: 0x0000186E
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000367C File Offset: 0x0000187C
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00003689 File Offset: 0x00001889
		public bool Enabled
		{
			get
			{
				return this.oOoo.oO__OO_O..Enabled;
			}
			set
			{
				this.oOoo.oO__OO_O..Enabled = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00003697 File Offset: 0x00001897
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000036A4 File Offset: 0x000018A4
		public Image Image
		{
			get
			{
				return this.oOoo.oO__OO_O..Image;
			}
			set
			{
				this.oOoo.oO__OO_O..Image = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000036B2 File Offset: 0x000018B2
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000036BF File Offset: 0x000018BF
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000036CD File Offset: 0x000018CD
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000036DA File Offset: 0x000018DA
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000036E8 File Offset: 0x000018E8
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000036F5 File Offset: 0x000018F5
		public bool Selected
		{
			get
			{
				return this.oOoo.oO__OO_O..Selected;
			}
			set
			{
				this.oOoo.oO__OO_O..Selected = true;
			}
		}

		// Token: 0x17000079 RID: 121
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Group this[string Name]
		{
			get
			{
				return this.Groups[Name];
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00003711 File Offset: 0x00001911
		public RibbonGroupCollection Groups
		{
			get
			{
				if (this.oOoo.oO__OO_O. == null)
				{
					this.oOoo.oO__OO_O. = new RibbonGroupCollection(this.oOoo.oO__OO_O..Groups);
				}
				return this.oOoo.oO__OO_O.;
			}
		}

		// Token: 0x0400002E RID: 46
		internal RibbonTab <<EMPTY_NAME>>;

		// Token: 0x0400002F RID: 47
		private RibbonGroupCollection <<EMPTY_NAME>>;
	}
}
