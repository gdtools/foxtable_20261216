using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x020000C1 RID: 193
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_o0OOOOo00oO
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x0003964C File Offset: 0x0003784C
		public o_o0OOOOo00oO()
		{
			this.oO_0.o0o0o. = O00O0_oo_.o0__.OO0_0.;
			this.O00oo.O. = O00O0_oo_.OoOO.o_0O.;
			this.Oo.0__O0_O. = O00O0_oo_.O00._.;
			this.O__o.O0_. = O00O0_oo_.O0o.oo_OO0.;
			this.oO_0.o0o0o. = O00O0_oo_.o0_0.0.;
			this.ooo_0.oo0o0. = O00O0_oo_.O__o00o0.Ooo.;
			this.Oo.0__O0_O. = O00O0_oo_.o0_0.0.;
			this.ooo_0.oo0o0. = O00O0_oo_.O00._.;
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x000396B7 File Offset: 0x000378B7
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x000396BF File Offset: 0x000378BF
		[DisplayName("默认菜单样式")]
		[TypeConverter(typeof(OOO0))]
		[Category("1.菜单样式")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("Office2013Green")]
		public string RibbonTheme
		{
			get
			{
				return this.oO_0.o0o0o.;
			}
			set
			{
				this.oO_0.o0o0o. = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000396C8 File Offset: 0x000378C8
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x000396D0 File Offset: 0x000378D0
		[DisplayName("菜单字体名称")]
		[TypeConverter(typeof(oOo))]
		[o_oo_oOo__(3.0)]
		[DefaultValue("宋体")]
		[Category("1.菜单样式")]
		public string RibbonFontName
		{
			get
			{
				return this.O__o.O0_.;
			}
			set
			{
				this.O__o.O0_. = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x000396D9 File Offset: 0x000378D9
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x000396E1 File Offset: 0x000378E1
		[Category("1.菜单样式")]
		[o_oo_oOo__(4.0)]
		[DisplayName("菜单字体大小")]
		[TypeConverter(typeof(O0oo_o0_0))]
		[DefaultValue(9)]
		public int RibbonFontSize
		{
			get
			{
				return this.oO_0.o0o0o.;
			}
			set
			{
				this.oO_0.o0o0o. = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x000396EA File Offset: 0x000378EA
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x000396F2 File Offset: 0x000378F2
		[o_oo_oOo__(1.0)]
		[DefaultValue("Office2013Green")]
		[TypeConverter(typeof(OOO0))]
		[DisplayName("默认表格样式")]
		[Category("2.表格样式")]
		public string GridTheme
		{
			get
			{
				return this.O00oo.O.;
			}
			set
			{
				this.O00oo.O. = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x000396FB File Offset: 0x000378FB
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00039703 File Offset: 0x00037903
		[DisplayName("关闭交替行显示")]
		[o_oo_oOo__(5.0)]
		[DefaultValue(false)]
		[Category("2.表格样式")]
		public bool DisableAlterRowMode
		{
			get
			{
				return this.ooo_0.oo0o0.;
			}
			set
			{
				this.ooo_0.oo0o0. = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0003970C File Offset: 0x0003790C
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00039714 File Offset: 0x00037914
		[Category("2.表格样式")]
		[DisplayName("交替行背景颜色")]
		[o_oo_oOo__(6.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		public Color AlterRowBackColor
		{
			get
			{
				return this.ooo_0.oo0o0.;
			}
			set
			{
				this.ooo_0.oo0o0. = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x0003971D File Offset: 0x0003791D
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00039725 File Offset: 0x00037925
		[o_oo_oOo__(7.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("2.表格样式")]
		[DisplayName("交替行字体颜色")]
		public Color AlterRowForeColor
		{
			get
			{
				return this.Oo.0__O0_O.;
			}
			set
			{
				this.Oo.0__O0_O. = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x0003972E File Offset: 0x0003792E
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x00039736 File Offset: 0x00037936
		[o_oo_oOo__(2.0)]
		[Category("3.控件样式")]
		[DisplayName("默认控件样式")]
		[DefaultValue("VS2013Green")]
		[TypeConverter(typeof(OOO0))]
		public string ControlTheme
		{
			get
			{
				return this.Oo.0__O0_O.;
			}
			set
			{
				this.Oo.0__O0_O. = value;
			}
		}

		// Token: 0x040002DB RID: 731
		private string <<EMPTY_NAME>>;

		// Token: 0x040002DC RID: 732
		private string <<EMPTY_NAME>>;

		// Token: 0x040002DD RID: 733
		private string <<EMPTY_NAME>>;

		// Token: 0x040002DE RID: 734
		private string <<EMPTY_NAME>>;

		// Token: 0x040002DF RID: 735
		private int <<EMPTY_NAME>>;

		// Token: 0x040002E0 RID: 736
		private Color <<EMPTY_NAME>>;

		// Token: 0x040002E1 RID: 737
		private Color <<EMPTY_NAME>>;

		// Token: 0x040002E2 RID: 738
		private bool <<EMPTY_NAME>>;
	}
}
