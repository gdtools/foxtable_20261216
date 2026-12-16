using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003FF RID: 1023
	internal class ComboboxProperty : ControlPropertyBase
	{
		// Token: 0x06004249 RID: 16969 RVA: 0x001C1A40 File Offset: 0x001BFC40
		public ComboboxProperty(ControlHolder A_0) : base(A_0)
		{
			this.oO_0OO0.0OO0. = true;
			this.OOOo._. = 11;
			this.O0o.Ooo_. = true;
			this.O0o.Ooo_. = 6;
			this.Oo_.o_00oo. = (C1DropDownControl)A_0.ChildControl;
			this.Oo_.o_00oo..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x0600424A RID: 16970 RVA: 0x001C1A8E File Offset: 0x001BFC8E
		// (set) Token: 0x0600424B RID: 16971 RVA: 0x001C1A96 File Offset: 0x001BFC96
		[DisplayName("名称")]
		[Category("基本")]
		[o_oo_oOo__(1.0)]
		public override string Name
		{
			get
			{
				return base.Name;
			}
			set
			{
				base.Name = value;
				if (Operators.CompareString(this.BindingField, "", true) == 0)
				{
					this.Oo_.o_00oo..Text = value;
				}
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x0600424C RID: 16972 RVA: 0x001C1ABE File Offset: 0x001BFCBE
		// (set) Token: 0x0600424D RID: 16973 RVA: 0x001C1AC6 File Offset: 0x001BFCC6
		[o_oo_oOo__(2.2)]
		[DisplayName("初始值")]
		[Category("基本")]
		[MergableProperty(false)]
		[DefaultValue("")]
		public string Value
		{
			get
			{
				return this.o0.O__0_.;
			}
			set
			{
				this.o0.O__0_. = value;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x0600424E RID: 16974 RVA: 0x001C1ACF File Offset: 0x001BFCCF
		// (set) Token: 0x0600424F RID: 16975 RVA: 0x001C1AD7 File Offset: 0x001BFCD7
		[DisplayName("绑定到")]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		public string BindingField
		{
			get
			{
				return this.oO_0OO0.0OO0.;
			}
			set
			{
				this.oO_0OO0.0OO0. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.Oo_.o_00oo..Text = value;
					return;
				}
				this.Oo_.o_00oo..Text = this.Name;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004250 RID: 16976 RVA: 0x001C1B0D File Offset: 0x001BFD0D
		// (set) Token: 0x06004251 RID: 16977 RVA: 0x001C1B15 File Offset: 0x001BFD15
		[o_oo_oOo__(2.3)]
		[Description("禁止用户修改。")]
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("只读")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.oOo_Oo0.O.;
			}
			set
			{
				this.oOo_Oo0.O. = value;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004252 RID: 16978 RVA: 0x001C1B20 File Offset: 0x001BFD20
		// (set) Token: 0x06004253 RID: 16979 RVA: 0x001C1B2E File Offset: 0x001BFD2E
		[Browsable(false)]
		[ooOO_0o__oO(false)]
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06004254 RID: 16980 RVA: 0x001C1B30 File Offset: 0x001BFD30
		// (set) Token: 0x06004255 RID: 16981 RVA: 0x001C1B42 File Offset: 0x001BFD42
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.Oo_.o_00oo.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.Oo_.o_00oo.
				});
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06004256 RID: 16982 RVA: 0x001C1B5E File Offset: 0x001BFD5E
		// (set) Token: 0x06004257 RID: 16983 RVA: 0x001C1B6B File Offset: 0x001BFD6B
		[Category("外观")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("文本位置")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.Oo_.o_00oo..TextAlign;
			}
			set
			{
				this.Oo_.o_00oo..TextAlign = value;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06004258 RID: 16984 RVA: 0x001C1B79 File Offset: 0x001BFD79
		// (set) Token: 0x06004259 RID: 16985 RVA: 0x001C1B86 File Offset: 0x001BFD86
		[Category("外观")]
		[o_oo_oOo__(0.4)]
		[DisplayName("边框样式")]
		[MergableProperty(true)]
		[DefaultValue(2)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.Oo_.o_00oo..BorderStyle;
			}
			set
			{
				this.Oo_.o_00oo..BorderStyle = value;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x0600425A RID: 16986 RVA: 0x001C1B94 File Offset: 0x001BFD94
		// (set) Token: 0x0600425B RID: 16987 RVA: 0x001C1BA1 File Offset: 0x001BFDA1
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(0.41)]
		[DefaultValue(-10197916)]
		public Color BorderColor
		{
			get
			{
				return this.Oo_.o_00oo..BorderColor;
			}
			set
			{
				this.Oo_.o_00oo..BorderColor = value;
				if (this.Oo_.o_00oo..BorderStyle != BorderStyle.FixedSingle)
				{
					this.Oo_.o_00oo..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x001C1BC9 File Offset: 0x001BFDC9
		// (set) Token: 0x0600425D RID: 16989 RVA: 0x001C1BD1 File Offset: 0x001BFDD1
		[DisplayName("允许直接输入")]
		[DefaultValue(true)]
		[Category("列表项目")]
		[Description("允许用户直接输入不在列表项目中的值")]
		[o_oo_oOo__(13.0)]
		[MergableProperty(true)]
		public bool AllowEditValue
		{
			get
			{
				return this.oO_0OO0.0OO0.;
			}
			set
			{
				this.oO_0OO0.0OO0. = value;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x0600425E RID: 16990 RVA: 0x001C1BDA File Offset: 0x001BFDDA
		// (set) Token: 0x0600425F RID: 16991 RVA: 0x001C1BE2 File Offset: 0x001BFDE2
		[DefaultValue(false)]
		[o_oo_oOo__(13.1)]
		[MergableProperty(false)]
		[DisplayName("启用输入助手")]
		[Category("列表项目")]
		[Description("在手工输入的时候，是否启用输入助手，以提高用户输入效率。")]
		public bool AutoComplete
		{
			get
			{
				return this.OO0oo__o00.__.;
			}
			set
			{
				this.OO0oo__o00.__. = value;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06004260 RID: 16992 RVA: 0x001C1BEB File Offset: 0x001BFDEB
		// (set) Token: 0x06004261 RID: 16993 RVA: 0x001C1BF3 File Offset: 0x001BFDF3
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[o_oo_oOo__(2.0)]
		[DisplayName("自定义项目")]
		[Category("列表项目")]
		[MergableProperty(true)]
		public string ComboList
		{
			get
			{
				return this.oo_._.;
			}
			set
			{
				this.oo_._. = value;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06004262 RID: 16994 RVA: 0x001C1BFC File Offset: 0x001BFDFC
		// (set) Token: 0x06004263 RID: 16995 RVA: 0x001C1C04 File Offset: 0x001BFE04
		[DisplayName("显示列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		public string DisplayMember
		{
			get
			{
				return this.O0__O._.;
			}
			set
			{
				this.O0__O._. = value;
				if (Operators.CompareString(this.oOOO_0o0o._Oo., "", true) == 0)
				{
					this.oOOO_0o0o._Oo. = value;
				}
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06004264 RID: 16996 RVA: 0x001C1C27 File Offset: 0x001BFE27
		// (set) Token: 0x06004265 RID: 16997 RVA: 0x001C1C2F File Offset: 0x001BFE2F
		[TypeConverter(typeof(Oo00))]
		[MergableProperty(false)]
		[o_oo_oOo__(5.0)]
		[DisplayName("取值列")]
		[Category("列表项目")]
		public string ValueMember
		{
			get
			{
				return this.oOOO_0o0o._Oo.;
			}
			set
			{
				this.oOOO_0o0o._Oo. = value;
				if (Operators.CompareString(this.O0__O._., "", true) == 0)
				{
					this.O0__O._. = value;
				}
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06004266 RID: 16998 RVA: 0x001C1C52 File Offset: 0x001BFE52
		// (set) Token: 0x06004267 RID: 16999 RVA: 0x001C1C5C File Offset: 0x001BFE5C
		[TypeConverter(typeof(o0_oO__O0__))]
		[DisplayName("数据表")]
		[MergableProperty(false)]
		[Category("列表项目")]
		[o_oo_oOo__(3.0)]
		[Description("候选项目来源表")]
		public string DataSource
		{
			get
			{
				return this.o_0O_.oo.;
			}
			set
			{
				this.o_0O_.oo. = value;
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.ValueMember = "";
					this.DisplayMember = "";
					return;
				}
				if (OO_00oOO.DataTables.Contains(value))
				{
					if (Operators.CompareString(this.DisplayMember, "", true) > 0 && !OO_00oOO.DataTables[value].DataCols.Contains(this.DisplayMember))
					{
						this.DisplayMember = "";
					}
					if (Operators.CompareString(this.ValueMember, "", true) > 0 && !OO_00oOO.DataTables[value].DataCols.Contains(this.ValueMember))
					{
						this.ValueMember = "";
					}
				}
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06004268 RID: 17000 RVA: 0x001C1D1A File Offset: 0x001BFF1A
		// (set) Token: 0x06004269 RID: 17001 RVA: 0x001C1D22 File Offset: 0x001BFF22
		[MergableProperty(false)]
		[o_oo_oOo__(6.0)]
		[Category("列表项目")]
		[DisplayName("过滤条件")]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		public string DataFilter
		{
			get
			{
				return this.OO0.O.;
			}
			set
			{
				this.OO0.O. = value;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x0600426A RID: 17002 RVA: 0x001C1D2B File Offset: 0x001BFF2B
		// (set) Token: 0x0600426B RID: 17003 RVA: 0x001C1D33 File Offset: 0x001BFF33
		[o_oo_oOo__(7.0)]
		[DisplayName("多列显示")]
		[Description("是否分多列显示项目。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Category("列表项目")]
		public bool MultiColumn
		{
			get
			{
				return this.O.oO0O_O00o0.;
			}
			set
			{
				this.O.oO0O_O00o0. = value;
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x0600426C RID: 17004 RVA: 0x001C1D3C File Offset: 0x001BFF3C
		// (set) Token: 0x0600426D RID: 17005 RVA: 0x001C1D44 File Offset: 0x001BFF44
		[DisplayName("每列宽度")]
		[Category("列表项目")]
		[o_oo_oOo__(8.0)]
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public int ColumnWidth
		{
			get
			{
				return this.OO.oO0O_0.;
			}
			set
			{
				this.OO.oO0O_0. = value;
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x0600426E RID: 17006 RVA: 0x001C1D4D File Offset: 0x001BFF4D
		// (set) Token: 0x0600426F RID: 17007 RVA: 0x001C1D55 File Offset: 0x001BFF55
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(10.0)]
		[DisplayName("下拉宽度")]
		[Category("列表项目")]
		[Description("指定下拉列表的宽度，设为0使用默认宽度，最小宽度为60")]
		public int DropDownWidth
		{
			get
			{
				return this.O._0O0_OO_.;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(60, value);
				}
				this.O._0O0_OO_. = value;
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06004270 RID: 17008 RVA: 0x001C1D6B File Offset: 0x001BFF6B
		// (set) Token: 0x06004271 RID: 17009 RVA: 0x001C1D73 File Offset: 0x001BFF73
		[Category("列表项目")]
		[o_oo_oOo__(11.0)]
		[DefaultValue(0)]
		[Description("指定下拉列表的高度，设为0使用默认高度，最小高度为28")]
		[DisplayName("下拉高度")]
		[MergableProperty(true)]
		public int DropDownHeight
		{
			get
			{
				return this.oo_._.;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(28, value);
				}
				this.oo_._. = value;
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06004272 RID: 17010 RVA: 0x001C1D89 File Offset: 0x001BFF89
		// (set) Token: 0x06004273 RID: 17011 RVA: 0x001C1D91 File Offset: 0x001BFF91
		[DefaultValue(11)]
		[o_oo_oOo__(12.0)]
		[DisplayName("最多显示项目数")]
		[Category("列表项目")]
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示")]
		[MergableProperty(true)]
		public int MaxDropDownItems
		{
			get
			{
				return this.OOOo._.;
			}
			set
			{
				value = Math.Max(1, value);
				this.OOOo._. = value;
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x001C1DA3 File Offset: 0x001BFFA3
		// (set) Token: 0x06004275 RID: 17013 RVA: 0x001C1DAB File Offset: 0x001BFFAB
		[o_oo_oOo__(13.0)]
		[DisplayName("项目间距")]
		[Category("列表项目")]
		[Description("列表项目间距，单位为像素")]
		[MergableProperty(true)]
		[DefaultValue(6)]
		public int ItemSpacing
		{
			get
			{
				return this.O0o.Ooo_.;
			}
			set
			{
				this.O0o.Ooo_. = value;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x001C1DB4 File Offset: 0x001BFFB4
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x001C1DBC File Offset: 0x001BFFBC
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("输入掩码")]
		[Category("输入控制")]
		public string EditMask
		{
			get
			{
				return this.o0.0_Oo0O.;
			}
			set
			{
				this.o0.0_Oo0O. = value;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x001C1DC5 File Offset: 0x001BFFC5
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x001C1DCD File Offset: 0x001BFFCD
		[o_oo_oOo__(2.1)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DisplayName("格式符号")]
		public string FormatString
		{
			get
			{
				return this.O._0O0_OO_.;
			}
			set
			{
				this.O._0O0_OO_. = value;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x001C1DD6 File Offset: 0x001BFFD6
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x001C1DDE File Offset: 0x001BFFDE
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
		[DisplayName("中文输入")]
		[Category("输入控制")]
		[MergableProperty(true)]
		public BooleanEnum ImeMode
		{
			get
			{
				return this.O._0O0_OO_.;
			}
			set
			{
				this.O._0O0_OO_. = value;
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x001C1DE7 File Offset: 0x001BFFE7
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x001C1DF4 File Offset: 0x001BFFF4
		[Description("允许用户输入的最大字符数。")]
		[MergableProperty(true)]
		[Category("输入控制")]
		[o_oo_oOo__(5.0)]
		[DisplayName("最大长度")]
		[DefaultValue(32767)]
		public int MaxLength
		{
			get
			{
				return this.Oo_.o_00oo..MaxLength;
			}
			set
			{
				this.Oo_.o_00oo..MaxLength = value;
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x001C1E02 File Offset: 0x001C0002
		// (set) Token: 0x0600427F RID: 17023 RVA: 0x001C1E0A File Offset: 0x001C000A
		[DisplayName("删除前空格")]
		[Category("输入控制")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[o_oo_oOo__(8.0)]
		public bool TrimStart
		{
			get
			{
				return this.OOOo._.;
			}
			set
			{
				this.OOOo._. = value;
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x001C1E13 File Offset: 0x001C0013
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x001C1E1B File Offset: 0x001C001B
		[o_oo_oOo__(9.0)]
		[MergableProperty(true)]
		[Category("输入控制")]
		[DefaultValue(true)]
		[DisplayName("删除尾空格")]
		public bool TrimEnd
		{
			get
			{
				return this.O0o.Ooo_.;
			}
			set
			{
				this.O0o.Ooo_. = value;
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x001C1E24 File Offset: 0x001C0024
		// (set) Token: 0x06004283 RID: 17027 RVA: 0x001C1E31 File Offset: 0x001C0031
		[MergableProperty(true)]
		[Category("输入控制")]
		[DefaultValue(0)]
		[DisplayName("大小写转换")]
		[o_oo_oOo__(10.0)]
		[Description("否在字符键入时修改其大小写格式。")]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.Oo_.o_00oo..CharacterCasing;
			}
			set
			{
				this.Oo_.o_00oo..CharacterCasing = value;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x001C1E3F File Offset: 0x001C003F
		// (set) Token: 0x06004285 RID: 17029 RVA: 0x001C1E4C File Offset: 0x001C004C
		[DisplayName("初始光标位置")]
		[DefaultValue(0)]
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.Oo_.o_00oo..InitialSelection;
			}
			set
			{
				this.Oo_.o_00oo..InitialSelection = value;
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x001C1E5A File Offset: 0x001C005A
		// (set) Token: 0x06004287 RID: 17031 RVA: 0x001C1E62 File Offset: 0x001C0062
		[o_00__("0768")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.1)]
		[Description("文本改变后执行")]
		[O0_O0O(true)]
		[Category("事件")]
		public EventString TextChanged
		{
			get
			{
				return this.O00__.o.;
			}
			set
			{
				this.O00__.o. = value;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x001C1E6B File Offset: 0x001C006B
		// (set) Token: 0x06004289 RID: 17033 RVA: 0x001C1E73 File Offset: 0x001C0073
		[Category("事件")]
		[Description("值改变后执行")]
		[o_00__("0769")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
		public EventString ValueChanged
		{
			get
			{
				return this.Oo000_ooo.___.;
			}
			set
			{
				this.Oo000_ooo.___. = value;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x001C1E7C File Offset: 0x001C007C
		// (set) Token: 0x0600428B RID: 17035 RVA: 0x001C1E84 File Offset: 0x001C0084
		[Category("事件")]
		[o_00__("0937")]
		[Description("从下拉列表中选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.3)]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.oOo_Oo0.O.;
			}
			set
			{
				this.oOo_Oo0.O. = value;
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x001C1E8D File Offset: 0x001C008D
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x001C1E95 File Offset: 0x001C0095
		[o_00__("0938")]
		[o_oo_oOo__(0.4)]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("格式化列表项目显示值的时候执行！")]
		[Category("事件")]
		public EventString ListItemFormat
		{
			get
			{
				return this.O.oO0O_O00o0.;
			}
			set
			{
				this.O.oO0O_O00o0. = value;
			}
		}

		// Token: 0x04001B30 RID: 6960
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001B31 RID: 6961
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B32 RID: 6962
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B33 RID: 6963
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B34 RID: 6964
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B35 RID: 6965
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B36 RID: 6966
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B37 RID: 6967
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B38 RID: 6968
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B39 RID: 6969
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B3A RID: 6970
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B3B RID: 6971
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B3C RID: 6972
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B3D RID: 6973
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B3E RID: 6974
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B3F RID: 6975
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B40 RID: 6976
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B41 RID: 6977
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B42 RID: 6978
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B43 RID: 6979
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B44 RID: 6980
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B45 RID: 6981
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B46 RID: 6982
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B47 RID: 6983
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B48 RID: 6984
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B49 RID: 6985
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B4A RID: 6986
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B4B RID: 6987
		private int <<EMPTY_NAME>>;
	}
}
