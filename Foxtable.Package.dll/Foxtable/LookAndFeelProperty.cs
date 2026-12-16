using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000329 RID: 809
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class LookAndFeelProperty
	{
		// Token: 0x06002D43 RID: 11587 RVA: 0x0013278C File Offset: 0x0013098C
		public LookAndFeelProperty()
		{
			this.o.__0o0. = true;
			this.OO0.0oooO. = Color.SteelBlue;
			this.oO0.0OOO0_O_. = Color.Red;
			this.o.ooOoo. = Color.Orange;
			this.oO__00.o_0o0. = Color.DarkGray;
			this.o_.Oo_o_. = Color.Salmon;
			this.oo00Ooo_O.0. = Color.BurlyWood;
			this.O0o_O0_O._Oo. = GridLineDirectionEnum.Both;
			this.OoO.00o0O___0_. = SystemColors.Control;
			this.O0o_O0_O._Oo. = GridStyleEnum.Default;
			this.o_0o_.O_o0. = GridWidthEnum.Default;
			this.OO.__0O. = Color.Transparent;
			this.OOoO_oo.0Oo. = Color.Transparent;
			this.Ooo.O0_o. = Color.Transparent;
			this.ooo_.0_0___O. = Color.Transparent;
			this.O.o_o. = Color.Transparent;
			this.o_____.0. = Color.Transparent;
			this.O__0_OOo._oo. = Color.Transparent;
			this.oO0o_.0OO. = Color.Transparent;
			this.O.0_OooO_oo. = Color.Transparent;
			this.OO_.o_00. = Color.Transparent;
			this.oo_o.O0oo. = Color.Transparent;
			this.OoO_0_o__OO_.o. = Color.Transparent;
			this.o0._O0_. = Color.Transparent;
			this.o_0o.o. = Color.Transparent;
			this.o0_Oo00_o._oO_. = Color.PaleGreen;
			this.O.O0_OO0. = SystemColors.WindowText;
			this.O__.o_o. = Color.LightYellow;
			this.oO_.0_. = SystemColors.WindowText;
			this.o__.o0OO0. = Color.Azure;
			this.O.o00o0_O0o. = SystemColors.WindowText;
			this.o0_oO0O.0_o. = Color.Snow;
			this.O0oo0.0. = SystemColors.WindowText;
			this.oO.O00_OoOoO0. = Color.Beige;
			this.oOO.oOO_000_. = SystemColors.WindowText;
			this.o.oooO0Ooo0_. = Color.AliceBlue;
			this.oO0_oO._ooo_. = SystemColors.WindowText;
			this.oooO00OO_.O_00. = Color.LightGoldenrodYellow;
			this.OO_._0o0O_. = SystemColors.WindowText;
			this.o00o0.O_o_O0o. = Color.Transparent;
			this.O_O.o_O_0. = Color.Transparent;
			this.O0O0OOo.0000_O. = Color.Transparent;
			this.OoO_0oOo.O00. = true;
			this.O_o.OO. = true;
			this.oO0O.oOo00OoO0. = true;
			this.o0O.0_oOOo0Oo_. = true;
			this.o._Oo0_0. = Color.Transparent;
			this.o.00_0_O. = Color.Transparent;
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x0013298F File Offset: 0x00130B8F
		// (set) Token: 0x06002D45 RID: 11589 RVA: 0x00132997 File Offset: 0x00130B97
		[Browsable(false)]
		public string UserStyle
		{
			get
			{
				return this.OO0.0oooO.;
			}
			set
			{
				this.OO0.0oooO. = value;
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x001329A0 File Offset: 0x00130BA0
		// (set) Token: 0x06002D47 RID: 11591 RVA: 0x001329A8 File Offset: 0x00130BA8
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[Description("如果显示了行号，则不显示锁定行标记。")]
		[Category("外观")]
		[DisplayName("显示行号")]
		public bool ShowLineNumber
		{
			get
			{
				return this.o.__0o0.;
			}
			set
			{
				this.o.__0o0. = value;
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x001329B1 File Offset: 0x00130BB1
		// (set) Token: 0x06002D49 RID: 11593 RVA: 0x001329B9 File Offset: 0x00130BB9
		[DisplayName("普通行")]
		[Category("行号颜色")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(-12156236)]
		public Color UnchangedRowHeaderForeColor
		{
			get
			{
				return this.OO0.0oooO.;
			}
			set
			{
				this.OO0.0oooO. = value;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x001329C2 File Offset: 0x00130BC2
		// (set) Token: 0x06002D4B RID: 11595 RVA: 0x001329CA File Offset: 0x00130BCA
		[DefaultValue(-65536)]
		[DisplayName("新增行")]
		[o_oo_oOo__(4.0)]
		[Category("行号颜色")]
		public Color AddedRowHeaderForeColor
		{
			get
			{
				return this.oO0.0OOO0_O_.;
			}
			set
			{
				this.oO0.0OOO0_O_. = value;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x001329D3 File Offset: 0x00130BD3
		// (set) Token: 0x06002D4D RID: 11597 RVA: 0x001329DB File Offset: 0x00130BDB
		[DisplayName("已修改行")]
		[o_oo_oOo__(5.0)]
		[Category("行号颜色")]
		[DefaultValue(-23296)]
		public Color ModifiedRowHeaderForeColor
		{
			get
			{
				return this.o.ooOoo.;
			}
			set
			{
				this.o.ooOoo. = value;
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x001329E4 File Offset: 0x00130BE4
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x001329EC File Offset: 0x00130BEC
		[DisplayName("普通行(锁定)")]
		[o_oo_oOo__(6.0)]
		[Category("行号颜色")]
		[DefaultValue(-5658199)]
		public Color LockedRowHeaderForeColor
		{
			get
			{
				return this.oO__00.o_0o0.;
			}
			set
			{
				this.oO__00.o_0o0. = value;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x001329F5 File Offset: 0x00130BF5
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x001329FD File Offset: 0x00130BFD
		[DisplayName("新增行(锁定)")]
		[Category("行号颜色")]
		[Description("被锁定的新增行")]
		[DefaultValue(-360334)]
		[o_oo_oOo__(7.0)]
		public Color LockedAddedRowHeaderForeColor
		{
			get
			{
				return this.o_.Oo_o_.;
			}
			set
			{
				this.o_.Oo_o_. = value;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x00132A06 File Offset: 0x00130C06
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x00132A0E File Offset: 0x00130C0E
		[o_oo_oOo__(8.0)]
		[DefaultValue(-2180985)]
		[Category("行号颜色")]
		[DisplayName("已修改行(锁定)")]
		[Description("被锁定的已修改行")]
		public Color LockedModifiedRowHeaderForeColor
		{
			get
			{
				return this.oo00Ooo_O.0.;
			}
			set
			{
				this.oo00Ooo_O.0. = value;
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002D54 RID: 11604 RVA: 0x00132A17 File Offset: 0x00130C17
		// (set) Token: 0x06002D55 RID: 11605 RVA: 0x00132A1F File Offset: 0x00130C1F
		[DefaultValue(0)]
		[o_oo_oOo__(7.0)]
		[Category("网格线")]
		[DisplayName("方向")]
		public GridLineDirectionEnum GridLineDirection
		{
			get
			{
				return this.O0o_O0_O._Oo.;
			}
			set
			{
				this.O0o_O0_O._Oo. = value;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002D56 RID: 11606 RVA: 0x00132A28 File Offset: 0x00130C28
		// (set) Token: 0x06002D57 RID: 11607 RVA: 0x00132A30 File Offset: 0x00130C30
		[DefaultValue(0)]
		[o_oo_oOo__(8.0)]
		[Category("网格线")]
		[DisplayName("类型")]
		public GridStyleEnum GridStyle
		{
			get
			{
				return this.O0o_O0_O._Oo.;
			}
			set
			{
				this.O0o_O0_O._Oo. = value;
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002D58 RID: 11608 RVA: 0x00132A39 File Offset: 0x00130C39
		// (set) Token: 0x06002D59 RID: 11609 RVA: 0x00132A41 File Offset: 0x00130C41
		[o_oo_oOo__(9.0)]
		[DisplayName("宽度")]
		[Category("网格线")]
		[DefaultValue(0)]
		public GridWidthEnum GridWidth
		{
			get
			{
				return this.o_0o_.O_o0.;
			}
			set
			{
				this.o_0o_.O_o0. = value;
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002D5A RID: 11610 RVA: 0x00132A4A File Offset: 0x00130C4A
		// (set) Token: 0x06002D5B RID: 11611 RVA: 0x00132A52 File Offset: 0x00130C52
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(10.0)]
		[DisplayName("颜色")]
		[Description("只有在网格类型为Flat、Dotted、Double的时候，网格线的颜色设置才有效。")]
		[DefaultValue(16777215)]
		[Category("网格线")]
		public Color GridColor
		{
			get
			{
				return this.OoO.00o0O___0_.;
			}
			set
			{
				this.OoO.00o0O___0_. = value;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x00132A5B File Offset: 0x00130C5B
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x00132A63 File Offset: 0x00130C63
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("A.数据区")]
		public Color BackColor
		{
			get
			{
				return this.OO.__0O.;
			}
			set
			{
				if (this.AlterRowBackColor == this.BackColor)
				{
					this.AlterRowBackColor = value;
				}
				this.OO.__0O. = value;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x00132A86 File Offset: 0x00130C86
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x00132A8E File Offset: 0x00130C8E
		[Category("A.数据区")]
		[DisplayName("字体颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		public Color ForeColor
		{
			get
			{
				return this.OOoO_oo.0Oo.;
			}
			set
			{
				if (this.AlterRowForeColor == this.ForeColor)
				{
					this.AlterRowForeColor = value;
				}
				this.OOoO_oo.0Oo. = value;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x00132AB1 File Offset: 0x00130CB1
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x00132AB9 File Offset: 0x00130CB9
		[DisplayName("背景颜色")]
		[Category("B.选定区")]
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		public Color HighlightBackColor
		{
			get
			{
				return this.Ooo.O0_o.;
			}
			set
			{
				this.Ooo.O0_o. = value;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x00132AC2 File Offset: 0x00130CC2
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x00132ACA File Offset: 0x00130CCA
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("字体颜色")]
		[Category("B.选定区")]
		[o_oo_oOo__(12.0)]
		public Color HighlightForeColor
		{
			get
			{
				return this.ooo_.0_0___O.;
			}
			set
			{
				this.ooo_.0_0___O. = value;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x00132AD3 File Offset: 0x00130CD3
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x00132ADB File Offset: 0x00130CDB
		[o_oo_oOo__(12.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("C.标题区")]
		[DisplayName("背景颜色")]
		[DefaultValue(16777215)]
		public Color FixedBackColor
		{
			get
			{
				return this.O.o_o.;
			}
			set
			{
				this.O.o_o. = value;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x00132AE4 File Offset: 0x00130CE4
		// (set) Token: 0x06002D67 RID: 11623 RVA: 0x00132AEC File Offset: 0x00130CEC
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("字体颜色")]
		[o_oo_oOo__(12.0)]
		[Category("C.标题区")]
		public Color FixedForeColor
		{
			get
			{
				return this.o_____.0.;
			}
			set
			{
				this.o_____.0. = value;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x00132AF5 File Offset: 0x00130CF5
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x00132AFD File Offset: 0x00130CFD
		[Category("D.选定标题区")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[DisplayName("背景颜色")]
		public Color SelectedHeaderBackColor
		{
			get
			{
				return this.o0._O0_.;
			}
			set
			{
				this.o0._O0_. = value;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x00132B06 File Offset: 0x00130D06
		// (set) Token: 0x06002D6B RID: 11627 RVA: 0x00132B0E File Offset: 0x00130D0E
		[Category("D.选定标题区")]
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[TypeConverter(typeof(ooOOO))]
		public Color SelectedHeaderForeColor
		{
			get
			{
				return this.o_0o.o.;
			}
			set
			{
				this.o_0o.o. = value;
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x00132B17 File Offset: 0x00130D17
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x00132B1F File Offset: 0x00130D1F
		[DisplayName("关闭交替显示")]
		[Category("E.交替行")]
		[o_oo_oOo__(10.9)]
		[DefaultValue(0)]
		public BooleanEnum DisableAlterRowMode
		{
			get
			{
				return this.o_0_O_.0000O00.;
			}
			set
			{
				this.o_0_O_.0000O00. = value;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x00132B28 File Offset: 0x00130D28
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x00132B30 File Offset: 0x00130D30
		[o_oo_oOo__(11.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("E.交替行")]
		[DefaultValue(16777215)]
		[DisplayName("背景颜色")]
		public Color AlterRowBackColor
		{
			get
			{
				return this.O.0_OooO_oo.;
			}
			set
			{
				this.O.0_OooO_oo. = value;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x00132B39 File Offset: 0x00130D39
		// (set) Token: 0x06002D71 RID: 11633 RVA: 0x00132B41 File Offset: 0x00130D41
		[DisplayName("字体颜色")]
		[o_oo_oOo__(12.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("E.交替行")]
		public Color AlterRowForeColor
		{
			get
			{
				return this.OO_.o_00.;
			}
			set
			{
				this.OO_.o_00. = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00132B4A File Offset: 0x00130D4A
		// (set) Token: 0x06002D73 RID: 11635 RVA: 0x00132B52 File Offset: 0x00130D52
		[DisplayName("背景颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("F.冻结区")]
		[o_oo_oOo__(11.0)]
		public Color FrozenBackColor
		{
			get
			{
				return this.O__0_OOo._oo.;
			}
			set
			{
				this.O__0_OOo._oo. = value;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x00132B5B File Offset: 0x00130D5B
		// (set) Token: 0x06002D75 RID: 11637 RVA: 0x00132B63 File Offset: 0x00130D63
		[Category("F.冻结区")]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		public Color frozenForeColor
		{
			get
			{
				return this.oO0o_.0OO.;
			}
			set
			{
				this.oO0o_.0OO. = value;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x00132B6C File Offset: 0x00130D6C
		// (set) Token: 0x06002D77 RID: 11639 RVA: 0x00132B74 File Offset: 0x00130D74
		[Category("G.焦点单元格")]
		[TypeConverter(typeof(ooOOO))]
		[DefaultValue(16777215)]
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		public Color FocusBackColor
		{
			get
			{
				return this.oo_o.O0oo.;
			}
			set
			{
				this.oo_o.O0oo. = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x00132B7D File Offset: 0x00130D7D
		// (set) Token: 0x06002D79 RID: 11641 RVA: 0x00132B85 File Offset: 0x00130D85
		[Category("G.焦点单元格")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		public Color FocusForeColor
		{
			get
			{
				return this.OoO_0_o__OO_.o.;
			}
			set
			{
				this.OoO_0_o__OO_.o. = value;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x00132B8E File Offset: 0x00130D8E
		// (set) Token: 0x06002D7B RID: 11643 RVA: 0x00132B96 File Offset: 0x00130D96
		[Category("H.已修改单元格")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		public Color ModifiedCellBackColor
		{
			get
			{
				return this.O_O.o_O_0.;
			}
			set
			{
				this.O_O.o_O_0. = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x00132B9F File Offset: 0x00130D9F
		// (set) Token: 0x06002D7D RID: 11645 RVA: 0x00132BA7 File Offset: 0x00130DA7
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("字体颜色")]
		[o_oo_oOo__(12.0)]
		[Category("H.已修改单元格")]
		[DefaultValue(16777215)]
		public Color ModifiedCellForeColor
		{
			get
			{
				return this.O0O0OOo.0000_O.;
			}
			set
			{
				this.O0O0OOo.0000_O. = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00132BB0 File Offset: 0x00130DB0
		// (set) Token: 0x06002D7F RID: 11647 RVA: 0x00132BB8 File Offset: 0x00130DB8
		[DisplayName("背景颜色")]
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("I.当前行")]
		public Color CurrentRowBackColor
		{
			get
			{
				return this.o._Oo0_0.;
			}
			set
			{
				this.o._Oo0_0. = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x00132BC1 File Offset: 0x00130DC1
		// (set) Token: 0x06002D81 RID: 11649 RVA: 0x00132BC9 File Offset: 0x00130DC9
		[TypeConverter(typeof(ooOOO))]
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
		[Category("I.当前行")]
		[DisplayName("字体颜色")]
		public Color CurrentRowForeColor
		{
			get
			{
				return this.o.00_0_O.;
			}
			set
			{
				this.o.00_0_O. = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00132BD2 File Offset: 0x00130DD2
		// (set) Token: 0x06002D83 RID: 11651 RVA: 0x00132BDA File Offset: 0x00130DDA
		[DefaultValue(-6751336)]
		[Category("J.总计行")]
		[o_oo_oOo__(11.0)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("背景颜色")]
		public Color GrandTotalBackColor
		{
			get
			{
				return this.o0_Oo00_o._oO_.;
			}
			set
			{
				this.o0_Oo00_o._oO_. = value;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x00132BE3 File Offset: 0x00130DE3
		// (set) Token: 0x06002D85 RID: 11653 RVA: 0x00132BEB File Offset: 0x00130DEB
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[Category("J.总计行")]
		[DefaultValue(-16777216)]
		public Color GrandTotalForeColor
		{
			get
			{
				return this.O.O0_OO0.;
			}
			set
			{
				this.O.O0_OO0. = value;
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x00132BF4 File Offset: 0x00130DF4
		// (set) Token: 0x06002D87 RID: 11655 RVA: 0x00132BFC File Offset: 0x00130DFC
		[Category("K.小计行0")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DefaultValue(-64)]
		public Color Subtotal0BackColor
		{
			get
			{
				return this.O__.o_o.;
			}
			set
			{
				this.O__.o_o. = value;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x00132C05 File Offset: 0x00130E05
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x00132C0D File Offset: 0x00130E0D
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[Category("K.小计行0")]
		public Color Subtotal0ForeColor
		{
			get
			{
				return this.oO_.0_.;
			}
			set
			{
				this.oO_.0_. = value;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x00132C16 File Offset: 0x00130E16
		// (set) Token: 0x06002D8B RID: 11659 RVA: 0x00132C1E File Offset: 0x00130E1E
		[o_oo_oOo__(11.0)]
		[Category("L.小计行1")]
		[DefaultValue(-2031617)]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		public Color Subtotal1BackColor
		{
			get
			{
				return this.o__.o0OO0.;
			}
			set
			{
				this.o__.o0OO0. = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x00132C27 File Offset: 0x00130E27
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x00132C2F File Offset: 0x00130E2F
		[o_oo_oOo__(12.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("L.小计行1")]
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
		public Color Subtotal1ForeColor
		{
			get
			{
				return this.O.o00o0_O0o.;
			}
			set
			{
				this.O.o00o0_O0o. = value;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x00132C38 File Offset: 0x00130E38
		// (set) Token: 0x06002D8F RID: 11663 RVA: 0x00132C40 File Offset: 0x00130E40
		[o_oo_oOo__(11.0)]
		[DefaultValue(-5004601)]
		[Category("M.小计行2")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		public Color Subtotal2BackColor
		{
			get
			{
				return this.o0_oO0O.0_o.;
			}
			set
			{
				this.o0_oO0O.0_o. = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x00132C49 File Offset: 0x00130E49
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x00132C51 File Offset: 0x00130E51
		[o_oo_oOo__(12.0)]
		[DefaultValue(-16777216)]
		[TypeConverter(typeof(ooOOO))]
		[Category("M.小计行2")]
		[DisplayName("字体颜色")]
		public Color Subtotal2ForeColor
		{
			get
			{
				return this.O0oo0.0.;
			}
			set
			{
				this.O0oo0.0. = value;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002D92 RID: 11666 RVA: 0x00132C5A File Offset: 0x00130E5A
		// (set) Token: 0x06002D93 RID: 11667 RVA: 0x00132C62 File Offset: 0x00130E62
		[DefaultValue(-2517356)]
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		[Category("N.小计行3")]
		public Color Subtotal3BackColor
		{
			get
			{
				return this.oO.O00_OoOoO0.;
			}
			set
			{
				this.oO.O00_OoOoO0. = value;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002D94 RID: 11668 RVA: 0x00132C6B File Offset: 0x00130E6B
		// (set) Token: 0x06002D95 RID: 11669 RVA: 0x00132C73 File Offset: 0x00130E73
		[DisplayName("字体颜色")]
		[o_oo_oOo__(12.0)]
		[Category("N.小计行3")]
		[DefaultValue(-16777216)]
		[TypeConverter(typeof(ooOOO))]
		public Color Subtotal3ForeColor
		{
			get
			{
				return this.oOO.oOO_000_.;
			}
			set
			{
				this.oOO.oOO_000_. = value;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002D96 RID: 11670 RVA: 0x00132C7C File Offset: 0x00130E7C
		// (set) Token: 0x06002D97 RID: 11671 RVA: 0x00132C84 File Offset: 0x00130E84
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[Category("O.小计行4")]
		[DisplayName("背景颜色")]
		[DefaultValue(-343920)]
		public Color Subtotal4BackColor
		{
			get
			{
				return this.o.oooO0Ooo0_.;
			}
			set
			{
				this.o.oooO0Ooo0_. = value;
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002D98 RID: 11672 RVA: 0x00132C8D File Offset: 0x00130E8D
		// (set) Token: 0x06002D99 RID: 11673 RVA: 0x00132C95 File Offset: 0x00130E95
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
		[Category("O.小计行4")]
		[TypeConverter(typeof(ooOOO))]
		public Color Subtotal4ForeColor
		{
			get
			{
				return this.oO0_oO._ooo_.;
			}
			set
			{
				this.oO0_oO._ooo_. = value;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002D9A RID: 11674 RVA: 0x00132C9E File Offset: 0x00130E9E
		// (set) Token: 0x06002D9B RID: 11675 RVA: 0x00132CA6 File Offset: 0x00130EA6
		[o_oo_oOo__(11.0)]
		[DefaultValue(-3942757)]
		[Category("P.小计行5")]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("背景颜色")]
		public Color Subtotal5BackColor
		{
			get
			{
				return this.oooO00OO_.O_00.;
			}
			set
			{
				this.oooO00OO_.O_00. = value;
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x00132CAF File Offset: 0x00130EAF
		// (set) Token: 0x06002D9D RID: 11677 RVA: 0x00132CB7 File Offset: 0x00130EB7
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
		[o_oo_oOo__(12.0)]
		[Category("P.小计行5")]
		[TypeConverter(typeof(ooOOO))]
		public Color Subtotal5ForeColor
		{
			get
			{
				return this.OO_._0o0O_.;
			}
			set
			{
				this.OO_._0o0O_. = value;
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x00132CC0 File Offset: 0x00130EC0
		// (set) Token: 0x06002D9F RID: 11679 RVA: 0x00132CC8 File Offset: 0x00130EC8
		[o_oo_oOo__(11.0)]
		[Category("Q.空白区")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		[DefaultValue(16777215)]
		public Color EmptyBackColor
		{
			get
			{
				return this.o00o0.O_o_O0o.;
			}
			set
			{
				this.o00o0.O_o_O0o. = value;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x00132CD1 File Offset: 0x00130ED1
		// (set) Token: 0x06002DA1 RID: 11681 RVA: 0x00132CD9 File Offset: 0x00130ED9
		[DisplayName("显示锁定表标记")]
		[DefaultValue(true)]
		[o_oo_oOo__(12.0)]
		[Category("外观")]
		public bool ShowLockTableIcon
		{
			get
			{
				return this.OoO_0oOo.O00.;
			}
			set
			{
				this.OoO_0oOo.O00. = value;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x00132CE2 File Offset: 0x00130EE2
		// (set) Token: 0x06002DA3 RID: 11683 RVA: 0x00132CEA File Offset: 0x00130EEA
		[DisplayName("显示锁定列标记")]
		[DefaultValue(true)]
		[o_oo_oOo__(13.0)]
		[Category("外观")]
		public bool ShowLockColumnIcon
		{
			get
			{
				return this.O_o.OO.;
			}
			set
			{
				this.O_o.OO. = value;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x00132CF3 File Offset: 0x00130EF3
		// (set) Token: 0x06002DA5 RID: 11685 RVA: 0x00132CFB File Offset: 0x00130EFB
		[o_oo_oOo__(14.0)]
		[Category("外观")]
		[DisplayName("显示锁定行标记")]
		[Description("在不显示行号的时候，是否在行标题处显示锁定行标记。")]
		[DefaultValue(true)]
		public bool ShowLockRowIcon
		{
			get
			{
				return this.oO0O.oOo00OoO0.;
			}
			set
			{
				this.oO0O.oOo00OoO0. = value;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002DA6 RID: 11686 RVA: 0x00132D04 File Offset: 0x00130F04
		// (set) Token: 0x06002DA7 RID: 11687 RVA: 0x00132D0C File Offset: 0x00130F0C
		[o_oo_oOo__(13.0)]
		[DefaultValue(true)]
		[DisplayName("显示排序标记")]
		[Category("外观")]
		public bool ShowSortIcon
		{
			get
			{
				return this.o0O.0_oOOo0Oo_.;
			}
			set
			{
				this.o0O.0_oOOo0Oo_. = value;
			}
		}

		// Token: 0x04001211 RID: 4625
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001212 RID: 4626
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001213 RID: 4627
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001214 RID: 4628
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001215 RID: 4629
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001216 RID: 4630
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001217 RID: 4631
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001218 RID: 4632
		private GridLineDirectionEnum <<EMPTY_NAME>>;

		// Token: 0x04001219 RID: 4633
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400121A RID: 4634
		private GridStyleEnum <<EMPTY_NAME>>;

		// Token: 0x0400121B RID: 4635
		private GridWidthEnum <<EMPTY_NAME>>;

		// Token: 0x0400121C RID: 4636
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400121D RID: 4637
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400121E RID: 4638
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400121F RID: 4639
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001220 RID: 4640
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001221 RID: 4641
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001222 RID: 4642
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001223 RID: 4643
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001224 RID: 4644
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001225 RID: 4645
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001226 RID: 4646
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001227 RID: 4647
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001228 RID: 4648
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001229 RID: 4649
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122A RID: 4650
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122B RID: 4651
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122C RID: 4652
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122D RID: 4653
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122E RID: 4654
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400122F RID: 4655
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001230 RID: 4656
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001231 RID: 4657
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001232 RID: 4658
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001233 RID: 4659
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001234 RID: 4660
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001235 RID: 4661
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001236 RID: 4662
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001237 RID: 4663
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001238 RID: 4664
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001239 RID: 4665
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400123A RID: 4666
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400123B RID: 4667
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400123C RID: 4668
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400123D RID: 4669
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400123E RID: 4670
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400123F RID: 4671
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001240 RID: 4672
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001241 RID: 4673
		private string <<EMPTY_NAME>>;

		// Token: 0x04001242 RID: 4674
		private BooleanEnum <<EMPTY_NAME>>;
	}
}
