using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200040C RID: 1036
	internal class CheckedComboBoxProperty : ControlPropertyBase
	{
		// Token: 0x06004489 RID: 17545 RVA: 0x001F0F3C File Offset: 0x001EF13C
		public CheckedComboBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_o.O_. = true;
			this.Oo.0o. = ',';
			this.O0o.oO0O. = 11;
			this.O.oO_O0o00O_. = true;
			this.oo__o.O0o. = true;
			this.OO.00O0. = (C1DropDownControl)A_0.ChildControl;
			this.OO.00O0..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x0600448A RID: 17546 RVA: 0x001F0F92 File Offset: 0x001EF192
		// (set) Token: 0x0600448B RID: 17547 RVA: 0x001F0F9A File Offset: 0x001EF19A
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[DisplayName("名称")]
		[Category("基本")]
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
					this.OO.00O0..Text = value;
				}
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x0600448C RID: 17548 RVA: 0x001F0FC2 File Offset: 0x001EF1C2
		// (set) Token: 0x0600448D RID: 17549 RVA: 0x001F0FCA File Offset: 0x001EF1CA
		[o_oo_oOo__(2.2)]
		[DisplayName("初始值")]
		[Category("基本")]
		[MergableProperty(true)]
		public string Value
		{
			get
			{
				return this.oO.oo_0O_o_.;
			}
			set
			{
				this.oO.oo_0O_o_. = value;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600448E RID: 17550 RVA: 0x001F0FD3 File Offset: 0x001EF1D3
		// (set) Token: 0x0600448F RID: 17551 RVA: 0x001F0FDB File Offset: 0x001EF1DB
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		public string BindingField
		{
			get
			{
				return this.O_o.O_.;
			}
			set
			{
				this.O_o.O_. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.OO.00O0..Text = value;
					return;
				}
				this.OO.00O0..Text = this.Name;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06004490 RID: 17552 RVA: 0x001F1011 File Offset: 0x001EF211
		// (set) Token: 0x06004491 RID: 17553 RVA: 0x001F1019 File Offset: 0x001EF219
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Category("基本")]
		[Description("禁止用户修改。")]
		[MergableProperty(true)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.Oo.0o.;
			}
			set
			{
				this.Oo.0o. = value;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06004492 RID: 17554 RVA: 0x001F1024 File Offset: 0x001EF224
		// (set) Token: 0x06004493 RID: 17555 RVA: 0x001F1032 File Offset: 0x001EF232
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

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06004494 RID: 17556 RVA: 0x001F1034 File Offset: 0x001EF234
		// (set) Token: 0x06004495 RID: 17557 RVA: 0x001F1046 File Offset: 0x001EF246
		[DisplayName("样式")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.OO.00O0.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.OO.00O0.
				});
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06004496 RID: 17558 RVA: 0x001F1062 File Offset: 0x001EF262
		// (set) Token: 0x06004497 RID: 17559 RVA: 0x001F106F File Offset: 0x001EF26F
		[o_oo_oOo__(1.0)]
		[DisplayName("文本位置")]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.OO.00O0..TextAlign;
			}
			set
			{
				this.OO.00O0..TextAlign = value;
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x001F107D File Offset: 0x001EF27D
		// (set) Token: 0x06004499 RID: 17561 RVA: 0x001F108A File Offset: 0x001EF28A
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(2)]
		[DisplayName("边框样式")]
		[o_oo_oOo__(0.4)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.OO.00O0..BorderStyle;
			}
			set
			{
				this.OO.00O0..BorderStyle = value;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x0600449A RID: 17562 RVA: 0x001F1098 File Offset: 0x001EF298
		// (set) Token: 0x0600449B RID: 17563 RVA: 0x001F10A5 File Offset: 0x001EF2A5
		[MergableProperty(true)]
		[DisplayName("边框颜色")]
		[DefaultValue(-10197916)]
		[o_oo_oOo__(0.41)]
		[Category("外观")]
		public Color BorderColor
		{
			get
			{
				return this.OO.00O0..BorderColor;
			}
			set
			{
				this.OO.00O0..BorderColor = value;
				if (this.OO.00O0..BorderStyle != BorderStyle.FixedSingle)
				{
					this.OO.00O0..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600449C RID: 17564 RVA: 0x001F10CD File Offset: 0x001EF2CD
		// (set) Token: 0x0600449D RID: 17565 RVA: 0x001F10D5 File Offset: 0x001EF2D5
		[DisplayName("自定义项目")]
		[Category("列表项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[MergableProperty(false)]
		public string ComboList
		{
			get
			{
				return this.OO__O._0.;
			}
			set
			{
				this.OO__O._0. = value;
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x0600449E RID: 17566 RVA: 0x001F10DE File Offset: 0x001EF2DE
		// (set) Token: 0x0600449F RID: 17567 RVA: 0x001F10E6 File Offset: 0x001EF2E6
		[TypeConverter(typeof(Oo00))]
		[DisplayName("显示列")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(false)]
		[Category("列表项目")]
		public string DisplayMember
		{
			get
			{
				return this.O.OoOO00o_O.;
			}
			set
			{
				this.O.OoOO00o_O. = value;
				if (Operators.CompareString(this.O0.o., "", true) == 0)
				{
					this.O0.o. = value;
				}
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x060044A0 RID: 17568 RVA: 0x001F1109 File Offset: 0x001EF309
		// (set) Token: 0x060044A1 RID: 17569 RVA: 0x001F1111 File Offset: 0x001EF311
		[TypeConverter(typeof(Oo00))]
		[Category("列表项目")]
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("取值列")]
		public string ValueMember
		{
			get
			{
				return this.O0.o.;
			}
			set
			{
				this.O0.o. = value;
				if (Operators.CompareString(this.O.OoOO00o_O., "", true) == 0)
				{
					this.O.OoOO00o_O. = value;
				}
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060044A2 RID: 17570 RVA: 0x001F1134 File Offset: 0x001EF334
		// (set) Token: 0x060044A3 RID: 17571 RVA: 0x001F113C File Offset: 0x001EF33C
		[o_oo_oOo__(2.0)]
		[TypeConverter(typeof(o0_oO__O0__))]
		[DisplayName("数据表")]
		[Category("列表项目")]
		[Description("候选项目来源表")]
		[MergableProperty(false)]
		public string DataSource
		{
			get
			{
				return this.o_00.0__.;
			}
			set
			{
				this.o_00.0__. = value;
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

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060044A4 RID: 17572 RVA: 0x001F11FA File Offset: 0x001EF3FA
		// (set) Token: 0x060044A5 RID: 17573 RVA: 0x001F1202 File Offset: 0x001EF402
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[Category("列表项目")]
		[MergableProperty(false)]
		[o_oo_oOo__(5.0)]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[DisplayName("过滤条件")]
		public string DataFilter
		{
			get
			{
				return this.o__ooO.0_O0OO0.;
			}
			set
			{
				this.o__ooO.0_O0OO0. = value;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x060044A6 RID: 17574 RVA: 0x001F120B File Offset: 0x001EF40B
		// (set) Token: 0x060044A7 RID: 17575 RVA: 0x001F1213 File Offset: 0x001EF413
		[DisplayName("分隔符")]
		[Category("列表项目")]
		[MergableProperty(true)]
		[DefaultValue(',')]
		[o_oo_oOo__(6.0)]
		[Description("用于分隔值的符号")]
		public char Separator
		{
			get
			{
				return this.Oo.0o.;
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) != 0)
				{
					this.Oo.0o. = value;
				}
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x060044A8 RID: 17576 RVA: 0x001F122F File Offset: 0x001EF42F
		// (set) Token: 0x060044A9 RID: 17577 RVA: 0x001F1237 File Offset: 0x001EF437
		[o_oo_oOo__(7.0)]
		[Category("列表项目")]
		[Description("是否分多列显示项目。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[DisplayName("多列显示")]
		public bool MultiColumn
		{
			get
			{
				return this.oo.OO.;
			}
			set
			{
				this.oo.OO. = value;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x060044AA RID: 17578 RVA: 0x001F1240 File Offset: 0x001EF440
		// (set) Token: 0x060044AB RID: 17579 RVA: 0x001F1248 File Offset: 0x001EF448
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(8.0)]
		[Description("设置多列显示时，各列的宽度。")]
		[DisplayName("每列宽度")]
		[Category("列表项目")]
		public int ColumnWidth
		{
			get
			{
				return this.o0.00___OoooO0.;
			}
			set
			{
				this.o0.00___OoooO0. = value;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x001F1251 File Offset: 0x001EF451
		// (set) Token: 0x060044AD RID: 17581 RVA: 0x001F1259 File Offset: 0x001EF459
		[Description("指定下拉列表的宽度，设为0使用默认宽度，最小宽度为130")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[Category("列表项目")]
		[o_oo_oOo__(9.0)]
		[DisplayName("下拉宽度")]
		public int DropDownWidth
		{
			get
			{
				return this.o.o0o.;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(130, value);
				}
				this.o.o0o. = value;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x001F1272 File Offset: 0x001EF472
		// (set) Token: 0x060044AF RID: 17583 RVA: 0x001F127A File Offset: 0x001EF47A
		[o_oo_oOo__(10.0)]
		[Category("列表项目")]
		[Description("指定下拉列表的高度，设为0使用默认高度，最小高度为52，仅在多列显示的时候有效")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("下拉高度")]
		public int DropDownHeight
		{
			get
			{
				return this.O0._O.;
			}
			set
			{
				if (value != 0)
				{
					value = Math.Max(52, value);
				}
				this.O0._O. = value;
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x001F1290 File Offset: 0x001EF490
		// (set) Token: 0x060044B1 RID: 17585 RVA: 0x001F1298 File Offset: 0x001EF498
		[o_oo_oOo__(11.0)]
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示，仅在单列显示的时候有效")]
		[MergableProperty(true)]
		[DefaultValue(11)]
		[DisplayName("最多显示项目数")]
		[Category("列表项目")]
		public int MaxDropDownItems
		{
			get
			{
				return this.O0o.oO0O.;
			}
			set
			{
				value = Math.Max(1, value);
				this.O0o.oO0O. = value;
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x001F12AA File Offset: 0x001EF4AA
		// (set) Token: 0x060044B3 RID: 17587 RVA: 0x001F12B2 File Offset: 0x001EF4B2
		[o_oo_oOo__(12.0)]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[DisplayName("允许直接输入")]
		[Category("列表项目")]
		[Description("允许用户直接输入不在列表项目中的值")]
		public bool AllowEditValue
		{
			get
			{
				return this.O_o.O_.;
			}
			set
			{
				this.O_o.O_. = value;
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060044B4 RID: 17588 RVA: 0x001F12BB File Offset: 0x001EF4BB
		// (set) Token: 0x060044B5 RID: 17589 RVA: 0x001F12C3 File Offset: 0x001EF4C3
		[MergableProperty(true)]
		[DefaultValue(true)]
		[Description("复选框是否在首次单击某项时切换。")]
		[DisplayName("自动选中")]
		[o_oo_oOo__(13.0)]
		[Category("列表项目")]
		public bool CheckOnClick
		{
			get
			{
				return this.O.oO_O0o00O_.;
			}
			set
			{
				this.O.oO_O0o00O_. = value;
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060044B6 RID: 17590 RVA: 0x001F12CC File Offset: 0x001EF4CC
		// (set) Token: 0x060044B7 RID: 17591 RVA: 0x001F12D4 File Offset: 0x001EF4D4
		[MergableProperty(true)]
		[DisplayName("输入掩码")]
		[Category("输入控制")]
		[o_oo_oOo__(2.0)]
		public string EditMask
		{
			get
			{
				return this.oO_o0o0_O_O_.o.;
			}
			set
			{
				this.oO_o0o0_O_O_.o. = value;
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x001F12DD File Offset: 0x001EF4DD
		// (set) Token: 0x060044B9 RID: 17593 RVA: 0x001F12E5 File Offset: 0x001EF4E5
		[DisplayName("格式符号")]
		[o_oo_oOo__(2.1)]
		[MergableProperty(true)]
		[Category("输入控制")]
		public string FormatString
		{
			get
			{
				return this.o.o0o.;
			}
			set
			{
				this.o.o0o. = value;
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x001F12EE File Offset: 0x001EF4EE
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x001F12F6 File Offset: 0x001EF4F6
		[Category("输入控制")]
		[o_oo_oOo__(3.0)]
		[DisplayName("中文输入")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public BooleanEnum ImeMode
		{
			get
			{
				return this.o.o0o.;
			}
			set
			{
				this.o.o0o. = value;
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x001F12FF File Offset: 0x001EF4FF
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x001F130C File Offset: 0x001EF50C
		[o_oo_oOo__(5.0)]
		[Category("输入控制")]
		[Description("允许用户输入的最大字符数。")]
		[MergableProperty(true)]
		[DefaultValue(32767)]
		[DisplayName("最大长度")]
		public int MaxLength
		{
			get
			{
				return this.OO.00O0..MaxLength;
			}
			set
			{
				this.OO.00O0..MaxLength = value;
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x001F131A File Offset: 0x001EF51A
		// (set) Token: 0x060044BF RID: 17599 RVA: 0x001F1322 File Offset: 0x001EF522
		[DisplayName("删除前空格")]
		[o_oo_oOo__(8.0)]
		[MergableProperty(true)]
		[DefaultValue(false)]
		[Category("输入控制")]
		public bool TrimStart
		{
			get
			{
				return this.O0o.oO0O.;
			}
			set
			{
				this.O0o.oO0O. = value;
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x060044C0 RID: 17600 RVA: 0x001F132B File Offset: 0x001EF52B
		// (set) Token: 0x060044C1 RID: 17601 RVA: 0x001F1333 File Offset: 0x001EF533
		[DefaultValue(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(9.0)]
		[Category("输入控制")]
		[DisplayName("删除尾空格")]
		public bool TrimEnd
		{
			get
			{
				return this.oo__o.O0o.;
			}
			set
			{
				this.oo__o.O0o. = value;
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x060044C2 RID: 17602 RVA: 0x001F133C File Offset: 0x001EF53C
		// (set) Token: 0x060044C3 RID: 17603 RVA: 0x001F1349 File Offset: 0x001EF549
		[DefaultValue(0)]
		[o_oo_oOo__(10.0)]
		[DisplayName("大小写转换")]
		[Category("输入控制")]
		[Description("否在字符键入时修改其大小写格式。")]
		[MergableProperty(true)]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.OO.00O0..CharacterCasing;
			}
			set
			{
				this.OO.00O0..CharacterCasing = value;
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x060044C4 RID: 17604 RVA: 0x001F1357 File Offset: 0x001EF557
		// (set) Token: 0x060044C5 RID: 17605 RVA: 0x001F1364 File Offset: 0x001EF564
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("初始光标位置")]
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.OO.00O0..InitialSelection;
			}
			set
			{
				this.OO.00O0..InitialSelection = value;
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x060044C6 RID: 17606 RVA: 0x001F1372 File Offset: 0x001EF572
		// (set) Token: 0x060044C7 RID: 17607 RVA: 0x001F137A File Offset: 0x001EF57A
		[o_00__("0937")]
		[Category("事件")]
		[Description("选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.Oo.0o.;
			}
			set
			{
				this.Oo.0o. = value;
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x060044C8 RID: 17608 RVA: 0x001F1383 File Offset: 0x001EF583
		// (set) Token: 0x060044C9 RID: 17609 RVA: 0x001F138B File Offset: 0x001EF58B
		[o_00__("0768")]
		[Category("事件")]
		[Description("内容改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
		public EventString TextChanged
		{
			get
			{
				return this.oo.OO.;
			}
			set
			{
				this.oo.OO. = value;
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x060044CA RID: 17610 RVA: 0x001F1394 File Offset: 0x001EF594
		// (set) Token: 0x060044CB RID: 17611 RVA: 0x001F139C File Offset: 0x001EF59C
		[Category("事件")]
		[o_00__("0938")]
		[Description("格式化列表项目显示值的时候执行！")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.4)]
		public EventString ListItemFormat
		{
			get
			{
				return this.O_Ooo0O.__o.;
			}
			set
			{
				this.O_Ooo0O.__o. = value;
			}
		}

		// Token: 0x04001BDB RID: 7131
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001BDC RID: 7132
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDD RID: 7133
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDE RID: 7134
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BDF RID: 7135
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE0 RID: 7136
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BE1 RID: 7137
		private char <<EMPTY_NAME>>;

		// Token: 0x04001BE2 RID: 7138
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE3 RID: 7139
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BE4 RID: 7140
		private int <<EMPTY_NAME>>;

		// Token: 0x04001BE5 RID: 7141
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE6 RID: 7142
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE7 RID: 7143
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE8 RID: 7144
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE9 RID: 7145
		private int <<EMPTY_NAME>>;

		// Token: 0x04001BEA RID: 7146
		private int <<EMPTY_NAME>>;

		// Token: 0x04001BEB RID: 7147
		private int <<EMPTY_NAME>>;

		// Token: 0x04001BEC RID: 7148
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BED RID: 7149
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BEE RID: 7150
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BEF RID: 7151
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BF0 RID: 7152
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BF1 RID: 7153
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BF2 RID: 7154
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BF3 RID: 7155
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BF4 RID: 7156
		private bool <<EMPTY_NAME>>;
	}
}
