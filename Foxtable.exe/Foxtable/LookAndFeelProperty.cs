using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000338 RID: 824
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class LookAndFeelProperty
	{
		// Token: 0x06002F62 RID: 12130 RVA: 0x00151C7C File Offset: 0x0014FE7C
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

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x00151E7F File Offset: 0x0015007F
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x00151E87 File Offset: 0x00150087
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

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x00151E90 File Offset: 0x00150090
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x00151E98 File Offset: 0x00150098
		[Category("外观")]
		[Description("如果显示了行号，则不显示锁定行标记。")]
		[DefaultValue(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x00151EA1 File Offset: 0x001500A1
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x00151EA9 File Offset: 0x001500A9
		[o_oo_oOo__(3.0)]
		[DefaultValue(-12156236)]
		[Category("行号颜色")]
		[DisplayName("普通行")]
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

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x00151EB2 File Offset: 0x001500B2
		// (set) Token: 0x06002F6A RID: 12138 RVA: 0x00151EBA File Offset: 0x001500BA
		[o_oo_oOo__(4.0)]
		[Category("行号颜色")]
		[DisplayName("新增行")]
		[DefaultValue(-65536)]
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

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x00151EC3 File Offset: 0x001500C3
		// (set) Token: 0x06002F6C RID: 12140 RVA: 0x00151ECB File Offset: 0x001500CB
		[DefaultValue(-23296)]
		[Category("行号颜色")]
		[o_oo_oOo__(5.0)]
		[DisplayName("已修改行")]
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

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x00151ED4 File Offset: 0x001500D4
		// (set) Token: 0x06002F6E RID: 12142 RVA: 0x00151EDC File Offset: 0x001500DC
		[Category("行号颜色")]
		[DefaultValue(-5658199)]
		[o_oo_oOo__(6.0)]
		[DisplayName("普通行(锁定)")]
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

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x00151EE5 File Offset: 0x001500E5
		// (set) Token: 0x06002F70 RID: 12144 RVA: 0x00151EED File Offset: 0x001500ED
		[Category("行号颜色")]
		[Description("被锁定的新增行")]
		[o_oo_oOo__(7.0)]
		[DisplayName("新增行(锁定)")]
		[DefaultValue(-360334)]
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

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x00151EF6 File Offset: 0x001500F6
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x00151EFE File Offset: 0x001500FE
		[Category("行号颜色")]
		[o_oo_oOo__(8.0)]
		[DisplayName("已修改行(锁定)")]
		[Description("被锁定的已修改行")]
		[DefaultValue(-2180985)]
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

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x00151F07 File Offset: 0x00150107
		// (set) Token: 0x06002F74 RID: 12148 RVA: 0x00151F0F File Offset: 0x0015010F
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

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x00151F18 File Offset: 0x00150118
		// (set) Token: 0x06002F76 RID: 12150 RVA: 0x00151F20 File Offset: 0x00150120
		[DefaultValue(0)]
		[DisplayName("类型")]
		[o_oo_oOo__(8.0)]
		[Category("网格线")]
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

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x00151F29 File Offset: 0x00150129
		// (set) Token: 0x06002F78 RID: 12152 RVA: 0x00151F31 File Offset: 0x00150131
		[DisplayName("宽度")]
		[o_oo_oOo__(9.0)]
		[DefaultValue(0)]
		[Category("网格线")]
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

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x00151F3A File Offset: 0x0015013A
		// (set) Token: 0x06002F7A RID: 12154 RVA: 0x00151F42 File Offset: 0x00150142
		[DisplayName("颜色")]
		[TypeConverter(typeof(ooOOO))]
		[Category("网格线")]
		[o_oo_oOo__(10.0)]
		[Description("只有在网格类型为Flat、Dotted、Double的时候，网格线的颜色设置才有效。")]
		[DefaultValue(16777215)]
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

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002F7B RID: 12155 RVA: 0x00151F4B File Offset: 0x0015014B
		// (set) Token: 0x06002F7C RID: 12156 RVA: 0x00151F53 File Offset: 0x00150153
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("A.数据区")]
		[DisplayName("背景颜色")]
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

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x00151F76 File Offset: 0x00150176
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x00151F7E File Offset: 0x0015017E
		[DisplayName("字体颜色")]
		[o_oo_oOo__(12.0)]
		[Category("A.数据区")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x00151FA1 File Offset: 0x001501A1
		// (set) Token: 0x06002F80 RID: 12160 RVA: 0x00151FA9 File Offset: 0x001501A9
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[Category("B.选定区")]
		[DisplayName("背景颜色")]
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

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x00151FB2 File Offset: 0x001501B2
		// (set) Token: 0x06002F82 RID: 12162 RVA: 0x00151FBA File Offset: 0x001501BA
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("B.选定区")]
		[DisplayName("字体颜色")]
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

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x00151FC3 File Offset: 0x001501C3
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x00151FCB File Offset: 0x001501CB
		[DisplayName("背景颜色")]
		[o_oo_oOo__(12.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("C.标题区")]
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

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x00151FD4 File Offset: 0x001501D4
		// (set) Token: 0x06002F86 RID: 12166 RVA: 0x00151FDC File Offset: 0x001501DC
		[o_oo_oOo__(12.0)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("字体颜色")]
		[Category("C.标题区")]
		[DefaultValue(16777215)]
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

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x00151FE5 File Offset: 0x001501E5
		// (set) Token: 0x06002F88 RID: 12168 RVA: 0x00151FED File Offset: 0x001501ED
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
		[Category("D.选定标题区")]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x00151FF6 File Offset: 0x001501F6
		// (set) Token: 0x06002F8A RID: 12170 RVA: 0x00151FFE File Offset: 0x001501FE
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[DefaultValue(16777215)]
		[DisplayName("字体颜色")]
		[Category("D.选定标题区")]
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

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x00152007 File Offset: 0x00150207
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x0015200F File Offset: 0x0015020F
		[o_oo_oOo__(10.9)]
		[DefaultValue(0)]
		[Category("E.交替行")]
		[DisplayName("关闭交替显示")]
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

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x00152018 File Offset: 0x00150218
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x00152020 File Offset: 0x00150220
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[Category("E.交替行")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x00152029 File Offset: 0x00150229
		// (set) Token: 0x06002F90 RID: 12176 RVA: 0x00152031 File Offset: 0x00150231
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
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

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x0015203A File Offset: 0x0015023A
		// (set) Token: 0x06002F92 RID: 12178 RVA: 0x00152042 File Offset: 0x00150242
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
		[Category("F.冻结区")]
		[DisplayName("背景颜色")]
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

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x0015204B File Offset: 0x0015024B
		// (set) Token: 0x06002F94 RID: 12180 RVA: 0x00152053 File Offset: 0x00150253
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
		[Category("F.冻结区")]
		[DisplayName("字体颜色")]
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

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x0015205C File Offset: 0x0015025C
		// (set) Token: 0x06002F96 RID: 12182 RVA: 0x00152064 File Offset: 0x00150264
		[Category("G.焦点单元格")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DefaultValue(16777215)]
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

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x0015206D File Offset: 0x0015026D
		// (set) Token: 0x06002F98 RID: 12184 RVA: 0x00152075 File Offset: 0x00150275
		[DisplayName("字体颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[Category("G.焦点单元格")]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x0015207E File Offset: 0x0015027E
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x00152086 File Offset: 0x00150286
		[Category("H.已修改单元格")]
		[DisplayName("背景颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x0015208F File Offset: 0x0015028F
		// (set) Token: 0x06002F9C RID: 12188 RVA: 0x00152097 File Offset: 0x00150297
		[o_oo_oOo__(12.0)]
		[Category("H.已修改单元格")]
		[DisplayName("字体颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x001520A0 File Offset: 0x001502A0
		// (set) Token: 0x06002F9E RID: 12190 RVA: 0x001520A8 File Offset: 0x001502A8
		[DefaultValue(16777215)]
		[o_oo_oOo__(11.0)]
		[Category("I.当前行")]
		[DisplayName("背景颜色")]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x001520B1 File Offset: 0x001502B1
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x001520B9 File Offset: 0x001502B9
		[TypeConverter(typeof(ooOOO))]
		[Category("I.当前行")]
		[DefaultValue(16777215)]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x001520C2 File Offset: 0x001502C2
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x001520CA File Offset: 0x001502CA
		[DefaultValue(-6751336)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		[Category("J.总计行")]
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

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x001520D3 File Offset: 0x001502D3
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x001520DB File Offset: 0x001502DB
		[Category("J.总计行")]
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x001520E4 File Offset: 0x001502E4
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x001520EC File Offset: 0x001502EC
		[o_oo_oOo__(11.0)]
		[DefaultValue(-64)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("背景颜色")]
		[Category("K.小计行0")]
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

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x001520F5 File Offset: 0x001502F5
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x001520FD File Offset: 0x001502FD
		[o_oo_oOo__(12.0)]
		[DisplayName("字体颜色")]
		[TypeConverter(typeof(ooOOO))]
		[Category("K.小计行0")]
		[DefaultValue(-16777216)]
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

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x00152106 File Offset: 0x00150306
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x0015210E File Offset: 0x0015030E
		[DefaultValue(-2031617)]
		[DisplayName("背景颜色")]
		[o_oo_oOo__(11.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("L.小计行1")]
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

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x00152117 File Offset: 0x00150317
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x0015211F File Offset: 0x0015031F
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x00152128 File Offset: 0x00150328
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x00152130 File Offset: 0x00150330
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[Category("M.小计行2")]
		[DisplayName("背景颜色")]
		[DefaultValue(-5004601)]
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

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x00152139 File Offset: 0x00150339
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x00152141 File Offset: 0x00150341
		[o_oo_oOo__(12.0)]
		[DefaultValue(-16777216)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("字体颜色")]
		[Category("M.小计行2")]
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

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x0015214A File Offset: 0x0015034A
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x00152152 File Offset: 0x00150352
		[o_oo_oOo__(11.0)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("背景颜色")]
		[Category("N.小计行3")]
		[DefaultValue(-2517356)]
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

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x0015215B File Offset: 0x0015035B
		// (set) Token: 0x06002FB4 RID: 12212 RVA: 0x00152163 File Offset: 0x00150363
		[DefaultValue(-16777216)]
		[o_oo_oOo__(12.0)]
		[Category("N.小计行3")]
		[DisplayName("字体颜色")]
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

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x0015216C File Offset: 0x0015036C
		// (set) Token: 0x06002FB6 RID: 12214 RVA: 0x00152174 File Offset: 0x00150374
		[DefaultValue(-343920)]
		[Category("O.小计行4")]
		[o_oo_oOo__(11.0)]
		[TypeConverter(typeof(ooOOO))]
		[DisplayName("背景颜色")]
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

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002FB7 RID: 12215 RVA: 0x0015217D File Offset: 0x0015037D
		// (set) Token: 0x06002FB8 RID: 12216 RVA: 0x00152185 File Offset: 0x00150385
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(12.0)]
		[Category("O.小计行4")]
		[DisplayName("字体颜色")]
		[DefaultValue(-16777216)]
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

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x0015218E File Offset: 0x0015038E
		// (set) Token: 0x06002FBA RID: 12218 RVA: 0x00152196 File Offset: 0x00150396
		[DisplayName("背景颜色")]
		[DefaultValue(-3942757)]
		[TypeConverter(typeof(ooOOO))]
		[o_oo_oOo__(11.0)]
		[Category("P.小计行5")]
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

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x0015219F File Offset: 0x0015039F
		// (set) Token: 0x06002FBC RID: 12220 RVA: 0x001521A7 File Offset: 0x001503A7
		[o_oo_oOo__(12.0)]
		[TypeConverter(typeof(ooOOO))]
		[Category("P.小计行5")]
		[DefaultValue(-16777216)]
		[DisplayName("字体颜色")]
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

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x001521B0 File Offset: 0x001503B0
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x001521B8 File Offset: 0x001503B8
		[Category("Q.空白区")]
		[o_oo_oOo__(11.0)]
		[DisplayName("背景颜色")]
		[DefaultValue(16777215)]
		[TypeConverter(typeof(ooOOO))]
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

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x001521C1 File Offset: 0x001503C1
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x001521C9 File Offset: 0x001503C9
		[DefaultValue(true)]
		[o_oo_oOo__(12.0)]
		[Category("外观")]
		[DisplayName("显示锁定表标记")]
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

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002FC1 RID: 12225 RVA: 0x001521D2 File Offset: 0x001503D2
		// (set) Token: 0x06002FC2 RID: 12226 RVA: 0x001521DA File Offset: 0x001503DA
		[DefaultValue(true)]
		[o_oo_oOo__(13.0)]
		[DisplayName("显示锁定列标记")]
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

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x001521E3 File Offset: 0x001503E3
		// (set) Token: 0x06002FC4 RID: 12228 RVA: 0x001521EB File Offset: 0x001503EB
		[DisplayName("显示锁定行标记")]
		[Description("在不显示行号的时候，是否在行标题处显示锁定行标记。")]
		[DefaultValue(true)]
		[o_oo_oOo__(14.0)]
		[Category("外观")]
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

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x001521F4 File Offset: 0x001503F4
		// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x001521FC File Offset: 0x001503FC
		[DisplayName("显示排序标记")]
		[o_oo_oOo__(13.0)]
		[DefaultValue(true)]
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

		// Token: 0x040012E1 RID: 4833
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012E2 RID: 4834
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E3 RID: 4835
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E4 RID: 4836
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E5 RID: 4837
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E6 RID: 4838
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E7 RID: 4839
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012E8 RID: 4840
		private GridLineDirectionEnum <<EMPTY_NAME>>;

		// Token: 0x040012E9 RID: 4841
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012EA RID: 4842
		private GridStyleEnum <<EMPTY_NAME>>;

		// Token: 0x040012EB RID: 4843
		private GridWidthEnum <<EMPTY_NAME>>;

		// Token: 0x040012EC RID: 4844
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012ED RID: 4845
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012EE RID: 4846
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012EF RID: 4847
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F0 RID: 4848
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F1 RID: 4849
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F2 RID: 4850
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F3 RID: 4851
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F4 RID: 4852
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F5 RID: 4853
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F6 RID: 4854
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F7 RID: 4855
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F8 RID: 4856
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012F9 RID: 4857
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FA RID: 4858
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FB RID: 4859
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FC RID: 4860
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FD RID: 4861
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FE RID: 4862
		private Color <<EMPTY_NAME>>;

		// Token: 0x040012FF RID: 4863
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001300 RID: 4864
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001301 RID: 4865
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001302 RID: 4866
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001303 RID: 4867
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001304 RID: 4868
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001305 RID: 4869
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001306 RID: 4870
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001307 RID: 4871
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001308 RID: 4872
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001309 RID: 4873
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400130A RID: 4874
		private Color <<EMPTY_NAME>>;

		// Token: 0x0400130B RID: 4875
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400130C RID: 4876
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400130D RID: 4877
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400130E RID: 4878
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400130F RID: 4879
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001310 RID: 4880
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001311 RID: 4881
		private string <<EMPTY_NAME>>;

		// Token: 0x04001312 RID: 4882
		private BooleanEnum <<EMPTY_NAME>>;
	}
}
