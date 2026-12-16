using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200040F RID: 1039
	internal class ComboboxProperty : ControlPropertyBase
	{
		// Token: 0x060044F8 RID: 17656 RVA: 0x001F172C File Offset: 0x001EF92C
		public ComboboxProperty(ControlHolder A_0) : base(A_0)
		{
			this.oO_0OO0.0OO0. = true;
			this.OOOo._. = 11;
			this.O0o.Ooo_. = true;
			this.O0o.Ooo_. = 6;
			this.Oo_.o_00oo. = (C1DropDownControl)A_0.ChildControl;
			this.Oo_.o_00oo..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060044F9 RID: 17657 RVA: 0x001F177A File Offset: 0x001EF97A
		// (set) Token: 0x060044FA RID: 17658 RVA: 0x001F1782 File Offset: 0x001EF982
		[Category("基本")]
		[o_oo_oOo__(1.0)]
		[DisplayName("名称")]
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

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060044FB RID: 17659 RVA: 0x001F17AA File Offset: 0x001EF9AA
		// (set) Token: 0x060044FC RID: 17660 RVA: 0x001F17B2 File Offset: 0x001EF9B2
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

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060044FD RID: 17661 RVA: 0x001F17BB File Offset: 0x001EF9BB
		// (set) Token: 0x060044FE RID: 17662 RVA: 0x001F17C3 File Offset: 0x001EF9C3
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[MergableProperty(false)]
		[Category("基本")]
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

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060044FF RID: 17663 RVA: 0x001F17F9 File Offset: 0x001EF9F9
		// (set) Token: 0x06004500 RID: 17664 RVA: 0x001F1801 File Offset: 0x001EFA01
		[o_oo_oOo__(2.3)]
		[DefaultValue(0)]
		[DisplayName("只读")]
		[Category("基本")]
		[Description("禁止用户修改。")]
		[MergableProperty(true)]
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

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06004501 RID: 17665 RVA: 0x001F180C File Offset: 0x001EFA0C
		// (set) Token: 0x06004502 RID: 17666 RVA: 0x001F181A File Offset: 0x001EFA1A
		[ooOO_0o__oO(false)]
		[Browsable(false)]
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

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x001F181C File Offset: 0x001EFA1C
		// (set) Token: 0x06004504 RID: 17668 RVA: 0x001F182E File Offset: 0x001EFA2E
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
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

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x001F184A File Offset: 0x001EFA4A
		// (set) Token: 0x06004506 RID: 17670 RVA: 0x001F1857 File Offset: 0x001EFA57
		[DisplayName("文本位置")]
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x001F1865 File Offset: 0x001EFA65
		// (set) Token: 0x06004508 RID: 17672 RVA: 0x001F1872 File Offset: 0x001EFA72
		[o_oo_oOo__(0.4)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(2)]
		[DisplayName("边框样式")]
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

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06004509 RID: 17673 RVA: 0x001F1880 File Offset: 0x001EFA80
		// (set) Token: 0x0600450A RID: 17674 RVA: 0x001F188D File Offset: 0x001EFA8D
		[Category("外观")]
		[o_oo_oOo__(0.41)]
		[DisplayName("边框颜色")]
		[DefaultValue(-10197916)]
		[MergableProperty(true)]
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

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x0600450B RID: 17675 RVA: 0x001F18B5 File Offset: 0x001EFAB5
		// (set) Token: 0x0600450C RID: 17676 RVA: 0x001F18BD File Offset: 0x001EFABD
		[MergableProperty(true)]
		[o_oo_oOo__(13.0)]
		[DisplayName("允许直接输入")]
		[Category("列表项目")]
		[Description("允许用户直接输入不在列表项目中的值")]
		[DefaultValue(true)]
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

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x001F18C6 File Offset: 0x001EFAC6
		// (set) Token: 0x0600450E RID: 17678 RVA: 0x001F18CE File Offset: 0x001EFACE
		[DefaultValue(false)]
		[o_oo_oOo__(13.1)]
		[Description("在手工输入的时候，是否启用输入助手，以提高用户输入效率。")]
		[MergableProperty(false)]
		[Category("列表项目")]
		[DisplayName("启用输入助手")]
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

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x001F18D7 File Offset: 0x001EFAD7
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x001F18DF File Offset: 0x001EFADF
		[Category("列表项目")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[DisplayName("自定义项目")]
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

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x001F18E8 File Offset: 0x001EFAE8
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x001F18F0 File Offset: 0x001EFAF0
		[TypeConverter(typeof(Oo00))]
		[o_oo_oOo__(4.0)]
		[DisplayName("显示列")]
		[Category("列表项目")]
		[MergableProperty(false)]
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

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06004513 RID: 17683 RVA: 0x001F1913 File Offset: 0x001EFB13
		// (set) Token: 0x06004514 RID: 17684 RVA: 0x001F191B File Offset: 0x001EFB1B
		[o_oo_oOo__(5.0)]
		[DisplayName("取值列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[MergableProperty(false)]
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

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x001F193E File Offset: 0x001EFB3E
		// (set) Token: 0x06004516 RID: 17686 RVA: 0x001F1948 File Offset: 0x001EFB48
		[Category("列表项目")]
		[MergableProperty(false)]
		[TypeConverter(typeof(o0_oO__O0__))]
		[o_oo_oOo__(3.0)]
		[DisplayName("数据表")]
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

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x001F1A06 File Offset: 0x001EFC06
		// (set) Token: 0x06004518 RID: 17688 RVA: 0x001F1A0E File Offset: 0x001EFC0E
		[MergableProperty(false)]
		[DisplayName("过滤条件")]
		[o_oo_oOo__(6.0)]
		[Category("列表项目")]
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

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06004519 RID: 17689 RVA: 0x001F1A17 File Offset: 0x001EFC17
		// (set) Token: 0x0600451A RID: 17690 RVA: 0x001F1A1F File Offset: 0x001EFC1F
		[Description("是否分多列显示项目。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Category("列表项目")]
		[DisplayName("多列显示")]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x0600451B RID: 17691 RVA: 0x001F1A28 File Offset: 0x001EFC28
		// (set) Token: 0x0600451C RID: 17692 RVA: 0x001F1A30 File Offset: 0x001EFC30
		[o_oo_oOo__(8.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("每列宽度")]
		[Category("列表项目")]
		[Description("设置多列显示时，各列的宽度。")]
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

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x0600451D RID: 17693 RVA: 0x001F1A39 File Offset: 0x001EFC39
		// (set) Token: 0x0600451E RID: 17694 RVA: 0x001F1A41 File Offset: 0x001EFC41
		[o_oo_oOo__(10.0)]
		[DefaultValue(0)]
		[DisplayName("下拉宽度")]
		[Category("列表项目")]
		[Description("指定下拉列表的宽度，设为0使用默认宽度，最小宽度为60")]
		[MergableProperty(true)]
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

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x001F1A57 File Offset: 0x001EFC57
		// (set) Token: 0x06004520 RID: 17696 RVA: 0x001F1A5F File Offset: 0x001EFC5F
		[DisplayName("下拉高度")]
		[Category("列表项目")]
		[Description("指定下拉列表的高度，设为0使用默认高度，最小高度为28")]
		[o_oo_oOo__(11.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x001F1A75 File Offset: 0x001EFC75
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x001F1A7D File Offset: 0x001EFC7D
		[DisplayName("最多显示项目数")]
		[Category("列表项目")]
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示")]
		[o_oo_oOo__(12.0)]
		[MergableProperty(true)]
		[DefaultValue(11)]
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

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x001F1A8F File Offset: 0x001EFC8F
		// (set) Token: 0x06004524 RID: 17700 RVA: 0x001F1A97 File Offset: 0x001EFC97
		[o_oo_oOo__(13.0)]
		[Category("列表项目")]
		[Description("列表项目间距，单位为像素")]
		[MergableProperty(true)]
		[DefaultValue(6)]
		[DisplayName("项目间距")]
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

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x001F1AA0 File Offset: 0x001EFCA0
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x001F1AA8 File Offset: 0x001EFCA8
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[Category("输入控制")]
		[DisplayName("输入掩码")]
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

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x001F1AB1 File Offset: 0x001EFCB1
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x001F1AB9 File Offset: 0x001EFCB9
		[o_oo_oOo__(2.1)]
		[DisplayName("格式符号")]
		[Category("输入控制")]
		[MergableProperty(true)]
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

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06004529 RID: 17705 RVA: 0x001F1AC2 File Offset: 0x001EFCC2
		// (set) Token: 0x0600452A RID: 17706 RVA: 0x001F1ACA File Offset: 0x001EFCCA
		[Category("输入控制")]
		[DisplayName("中文输入")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x0600452B RID: 17707 RVA: 0x001F1AD3 File Offset: 0x001EFCD3
		// (set) Token: 0x0600452C RID: 17708 RVA: 0x001F1AE0 File Offset: 0x001EFCE0
		[o_oo_oOo__(5.0)]
		[DisplayName("最大长度")]
		[Category("输入控制")]
		[Description("允许用户输入的最大字符数。")]
		[MergableProperty(true)]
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

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x001F1AEE File Offset: 0x001EFCEE
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x001F1AF6 File Offset: 0x001EFCF6
		[o_oo_oOo__(8.0)]
		[DisplayName("删除前空格")]
		[Category("输入控制")]
		[DefaultValue(false)]
		[MergableProperty(true)]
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

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x001F1AFF File Offset: 0x001EFCFF
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x001F1B07 File Offset: 0x001EFD07
		[o_oo_oOo__(9.0)]
		[Category("输入控制")]
		[DefaultValue(true)]
		[MergableProperty(true)]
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

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x001F1B10 File Offset: 0x001EFD10
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x001F1B1D File Offset: 0x001EFD1D
		[DisplayName("大小写转换")]
		[o_oo_oOo__(10.0)]
		[Category("输入控制")]
		[Description("否在字符键入时修改其大小写格式。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x001F1B2B File Offset: 0x001EFD2B
		// (set) Token: 0x06004534 RID: 17716 RVA: 0x001F1B38 File Offset: 0x001EFD38
		[MergableProperty(true)]
		[o_oo_oOo__(11.0)]
		[DisplayName("初始光标位置")]
		[Category("输入控制")]
		[DefaultValue(0)]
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

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06004535 RID: 17717 RVA: 0x001F1B46 File Offset: 0x001EFD46
		// (set) Token: 0x06004536 RID: 17718 RVA: 0x001F1B4E File Offset: 0x001EFD4E
		[o_00__("0768")]
		[Description("文本改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06004537 RID: 17719 RVA: 0x001F1B57 File Offset: 0x001EFD57
		// (set) Token: 0x06004538 RID: 17720 RVA: 0x001F1B5F File Offset: 0x001EFD5F
		[o_00__("0769")]
		[Description("值改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06004539 RID: 17721 RVA: 0x001F1B68 File Offset: 0x001EFD68
		// (set) Token: 0x0600453A RID: 17722 RVA: 0x001F1B70 File Offset: 0x001EFD70
		[o_00__("0937")]
		[Description("从下拉列表中选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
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

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x0600453B RID: 17723 RVA: 0x001F1B79 File Offset: 0x001EFD79
		// (set) Token: 0x0600453C RID: 17724 RVA: 0x001F1B81 File Offset: 0x001EFD81
		[o_00__("0938")]
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x04001C05 RID: 7173
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001C06 RID: 7174
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C07 RID: 7175
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C08 RID: 7176
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C09 RID: 7177
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C0A RID: 7178
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C0B RID: 7179
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C0C RID: 7180
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C0D RID: 7181
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C0E RID: 7182
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C0F RID: 7183
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C10 RID: 7184
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C11 RID: 7185
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C12 RID: 7186
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C13 RID: 7187
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C14 RID: 7188
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C15 RID: 7189
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C16 RID: 7190
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C17 RID: 7191
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C18 RID: 7192
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C19 RID: 7193
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C1A RID: 7194
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C1B RID: 7195
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C1C RID: 7196
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C1D RID: 7197
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C1E RID: 7198
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C1F RID: 7199
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C20 RID: 7200
		private int <<EMPTY_NAME>>;
	}
}
