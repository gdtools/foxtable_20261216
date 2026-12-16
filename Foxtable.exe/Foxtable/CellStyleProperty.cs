using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000332 RID: 818
	internal class CellStyleProperty
	{
		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x0014FFB7 File Offset: 0x0014E1B7
		// (set) Token: 0x06002DA0 RID: 11680 RVA: 0x0014FFBF File Offset: 0x0014E1BF
		[DisplayName("加粗")]
		[DefaultValue(false)]
		[o_oo_oOo__(1.0)]
		[Category("字体")]
		public bool FontBold
		{
			get
			{
				return this.OO00.00.;
			}
			set
			{
				this.OO00.00. = value;
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002DA1 RID: 11681 RVA: 0x0014FFC8 File Offset: 0x0014E1C8
		// (set) Token: 0x06002DA2 RID: 11682 RVA: 0x0014FFD0 File Offset: 0x0014E1D0
		[o_oo_oOo__(2.0)]
		[DisplayName("下划线")]
		[DefaultValue(false)]
		[Category("字体")]
		public bool FontUnderLine
		{
			get
			{
				return this.oO._.;
			}
			set
			{
				this.oO._. = value;
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x0014FFD9 File Offset: 0x0014E1D9
		// (set) Token: 0x06002DA4 RID: 11684 RVA: 0x0014FFE1 File Offset: 0x0014E1E1
		[DefaultValue(false)]
		[DisplayName("删除线")]
		[o_oo_oOo__(3.0)]
		[Category("字体")]
		public bool FontStrikeout
		{
			get
			{
				return this.OOoo._0__o0___.;
			}
			set
			{
				this.OOoo._0__o0___. = value;
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x0014FFEA File Offset: 0x0014E1EA
		// (set) Token: 0x06002DA6 RID: 11686 RVA: 0x0014FFF2 File Offset: 0x0014E1F2
		[o_oo_oOo__(4.0)]
		[DisplayName("字体颜色")]
		[Category("颜色")]
		public Color ForeColor
		{
			get
			{
				return this.O000O_0O.o000_.;
			}
			set
			{
				this.O000O_0O.o000_. = value;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002DA7 RID: 11687 RVA: 0x0014FFFB File Offset: 0x0014E1FB
		// (set) Token: 0x06002DA8 RID: 11688 RVA: 0x00150003 File Offset: 0x0014E203
		[Category("颜色")]
		[o_oo_oOo__(5.0)]
		[DisplayName("背景颜色")]
		public Color BackColor
		{
			get
			{
				return this.o_O__o_o.0O00O.;
			}
			set
			{
				this.o_O__o_o.0O00O. = value;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002DA9 RID: 11689 RVA: 0x0015000C File Offset: 0x0014E20C
		// (set) Token: 0x06002DAA RID: 11690 RVA: 0x00150014 File Offset: 0x0014E214
		[Category("基本")]
		[o_oo_oOo__(6.0)]
		[DisplayName("名称")]
		public string Name
		{
			get
			{
				return this.O000O_0O.o000_.;
			}
			set
			{
				this.O000O_0O.o000_. = value;
			}
		}

		// Token: 0x04001273 RID: 4723
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001274 RID: 4724
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001275 RID: 4725
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001276 RID: 4726
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001277 RID: 4727
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001278 RID: 4728
		private string <<EMPTY_NAME>>;
	}
}
