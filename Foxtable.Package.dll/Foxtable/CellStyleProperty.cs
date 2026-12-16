using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000323 RID: 803
	internal class CellStyleProperty
	{
		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x00130A6F File Offset: 0x0012EC6F
		// (set) Token: 0x06002B81 RID: 11137 RVA: 0x00130A77 File Offset: 0x0012EC77
		[o_oo_oOo__(1.0)]
		[Category("字体")]
		[DisplayName("加粗")]
		[DefaultValue(false)]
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

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x00130A80 File Offset: 0x0012EC80
		// (set) Token: 0x06002B83 RID: 11139 RVA: 0x00130A88 File Offset: 0x0012EC88
		[DisplayName("下划线")]
		[DefaultValue(false)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x00130A91 File Offset: 0x0012EC91
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x00130A99 File Offset: 0x0012EC99
		[o_oo_oOo__(3.0)]
		[DisplayName("删除线")]
		[DefaultValue(false)]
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

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x00130AA2 File Offset: 0x0012ECA2
		// (set) Token: 0x06002B87 RID: 11143 RVA: 0x00130AAA File Offset: 0x0012ECAA
		[DisplayName("字体颜色")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002B88 RID: 11144 RVA: 0x00130AB3 File Offset: 0x0012ECB3
		// (set) Token: 0x06002B89 RID: 11145 RVA: 0x00130ABB File Offset: 0x0012ECBB
		[o_oo_oOo__(5.0)]
		[Category("颜色")]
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

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x00130AC4 File Offset: 0x0012ECC4
		// (set) Token: 0x06002B8B RID: 11147 RVA: 0x00130ACC File Offset: 0x0012ECCC
		[o_oo_oOo__(6.0)]
		[DisplayName("名称")]
		[Category("基本")]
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

		// Token: 0x040011A3 RID: 4515
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011A4 RID: 4516
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011A5 RID: 4517
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011A6 RID: 4518
		private Color <<EMPTY_NAME>>;

		// Token: 0x040011A7 RID: 4519
		private Color <<EMPTY_NAME>>;

		// Token: 0x040011A8 RID: 4520
		private string <<EMPTY_NAME>>;
	}
}
