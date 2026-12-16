using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003FC RID: 1020
	internal class CheckedComboBoxProperty : ControlPropertyBase
	{
		// Token: 0x060041DA RID: 16858 RVA: 0x001C1250 File Offset: 0x001BF450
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

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x060041DB RID: 16859 RVA: 0x001C12A6 File Offset: 0x001BF4A6
		// (set) Token: 0x060041DC RID: 16860 RVA: 0x001C12AE File Offset: 0x001BF4AE
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		[Category("基本")]
		[MergableProperty(false)]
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

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x060041DD RID: 16861 RVA: 0x001C12D6 File Offset: 0x001BF4D6
		// (set) Token: 0x060041DE RID: 16862 RVA: 0x001C12DE File Offset: 0x001BF4DE
		[MergableProperty(true)]
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		[DisplayName("初始值")]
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

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x001C12E7 File Offset: 0x001BF4E7
		// (set) Token: 0x060041E0 RID: 16864 RVA: 0x001C12EF File Offset: 0x001BF4EF
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[DisplayName("绑定到")]
		[o_oo_oOo__(2.1)]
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

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x001C1325 File Offset: 0x001BF525
		// (set) Token: 0x060041E2 RID: 16866 RVA: 0x001C132D File Offset: 0x001BF52D
		[DefaultValue(0)]
		[Description("禁止用户修改。")]
		[o_oo_oOo__(2.3)]
		[MergableProperty(true)]
		[DisplayName("只读")]
		[Category("基本")]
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

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x060041E3 RID: 16867 RVA: 0x001C1338 File Offset: 0x001BF538
		// (set) Token: 0x060041E4 RID: 16868 RVA: 0x001C1346 File Offset: 0x001BF546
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

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x060041E5 RID: 16869 RVA: 0x001C1348 File Offset: 0x001BF548
		// (set) Token: 0x060041E6 RID: 16870 RVA: 0x001C135A File Offset: 0x001BF55A
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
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

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x060041E7 RID: 16871 RVA: 0x001C1376 File Offset: 0x001BF576
		// (set) Token: 0x060041E8 RID: 16872 RVA: 0x001C1383 File Offset: 0x001BF583
		[DisplayName("文本位置")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x060041E9 RID: 16873 RVA: 0x001C1391 File Offset: 0x001BF591
		// (set) Token: 0x060041EA RID: 16874 RVA: 0x001C139E File Offset: 0x001BF59E
		[MergableProperty(true)]
		[o_oo_oOo__(0.4)]
		[DisplayName("边框样式")]
		[Category("外观")]
		[DefaultValue(2)]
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

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x060041EB RID: 16875 RVA: 0x001C13AC File Offset: 0x001BF5AC
		// (set) Token: 0x060041EC RID: 16876 RVA: 0x001C13B9 File Offset: 0x001BF5B9
		[DefaultValue(-10197916)]
		[o_oo_oOo__(0.41)]
		[DisplayName("边框颜色")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x060041ED RID: 16877 RVA: 0x001C13E1 File Offset: 0x001BF5E1
		// (set) Token: 0x060041EE RID: 16878 RVA: 0x001C13E9 File Offset: 0x001BF5E9
		[Category("列表项目")]
		[o_oo_oOo__(1.0)]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[DisplayName("自定义项目")]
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

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x060041EF RID: 16879 RVA: 0x001C13F2 File Offset: 0x001BF5F2
		// (set) Token: 0x060041F0 RID: 16880 RVA: 0x001C13FA File Offset: 0x001BF5FA
		[MergableProperty(false)]
		[TypeConverter(typeof(Oo00))]
		[Category("列表项目")]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示列")]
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

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x001C141D File Offset: 0x001BF61D
		// (set) Token: 0x060041F2 RID: 16882 RVA: 0x001C1425 File Offset: 0x001BF625
		[MergableProperty(false)]
		[TypeConverter(typeof(Oo00))]
		[Category("列表项目")]
		[DisplayName("取值列")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x001C1448 File Offset: 0x001BF648
		// (set) Token: 0x060041F4 RID: 16884 RVA: 0x001C1450 File Offset: 0x001BF650
		[MergableProperty(false)]
		[DisplayName("数据表")]
		[Description("候选项目来源表")]
		[TypeConverter(typeof(o0_oO__O0__))]
		[o_oo_oOo__(2.0)]
		[Category("列表项目")]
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

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x001C150E File Offset: 0x001BF70E
		// (set) Token: 0x060041F6 RID: 16886 RVA: 0x001C1516 File Offset: 0x001BF716
		[o_oo_oOo__(5.0)]
		[Category("列表项目")]
		[MergableProperty(false)]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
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

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x001C151F File Offset: 0x001BF71F
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x001C1527 File Offset: 0x001BF727
		[DefaultValue(',')]
		[MergableProperty(true)]
		[o_oo_oOo__(6.0)]
		[Description("用于分隔值的符号")]
		[DisplayName("分隔符")]
		[Category("列表项目")]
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

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x001C1543 File Offset: 0x001BF743
		// (set) Token: 0x060041FA RID: 16890 RVA: 0x001C154B File Offset: 0x001BF74B
		[Description("是否分多列显示项目。")]
		[MergableProperty(true)]
		[DefaultValue(false)]
		[Category("列表项目")]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x001C1554 File Offset: 0x001BF754
		// (set) Token: 0x060041FC RID: 16892 RVA: 0x001C155C File Offset: 0x001BF75C
		[o_oo_oOo__(8.0)]
		[Category("列表项目")]
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("每列宽度")]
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

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060041FD RID: 16893 RVA: 0x001C1565 File Offset: 0x001BF765
		// (set) Token: 0x060041FE RID: 16894 RVA: 0x001C156D File Offset: 0x001BF76D
		[o_oo_oOo__(9.0)]
		[Description("指定下拉列表的宽度，设为0使用默认宽度，最小宽度为130")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("下拉宽度")]
		[Category("列表项目")]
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

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060041FF RID: 16895 RVA: 0x001C1586 File Offset: 0x001BF786
		// (set) Token: 0x06004200 RID: 16896 RVA: 0x001C158E File Offset: 0x001BF78E
		[Description("指定下拉列表的高度，设为0使用默认高度，最小高度为52，仅在多列显示的时候有效")]
		[o_oo_oOo__(10.0)]
		[DefaultValue(0)]
		[Category("列表项目")]
		[DisplayName("下拉高度")]
		[MergableProperty(true)]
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

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x001C15A4 File Offset: 0x001BF7A4
		// (set) Token: 0x06004202 RID: 16898 RVA: 0x001C15AC File Offset: 0x001BF7AC
		[Description("每次最多显示的下拉项目数，超出范围的项目需要滚动才能显示，仅在单列显示的时候有效")]
		[MergableProperty(true)]
		[DefaultValue(11)]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x001C15BE File Offset: 0x001BF7BE
		// (set) Token: 0x06004204 RID: 16900 RVA: 0x001C15C6 File Offset: 0x001BF7C6
		[DisplayName("允许直接输入")]
		[Description("允许用户直接输入不在列表项目中的值")]
		[o_oo_oOo__(12.0)]
		[Category("列表项目")]
		[DefaultValue(true)]
		[MergableProperty(true)]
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

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x001C15CF File Offset: 0x001BF7CF
		// (set) Token: 0x06004206 RID: 16902 RVA: 0x001C15D7 File Offset: 0x001BF7D7
		[Description("复选框是否在首次单击某项时切换。")]
		[DefaultValue(true)]
		[o_oo_oOo__(13.0)]
		[DisplayName("自动选中")]
		[MergableProperty(true)]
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

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x001C15E0 File Offset: 0x001BF7E0
		// (set) Token: 0x06004208 RID: 16904 RVA: 0x001C15E8 File Offset: 0x001BF7E8
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("输入掩码")]
		[Category("输入控制")]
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

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06004209 RID: 16905 RVA: 0x001C15F1 File Offset: 0x001BF7F1
		// (set) Token: 0x0600420A RID: 16906 RVA: 0x001C15F9 File Offset: 0x001BF7F9
		[o_oo_oOo__(2.1)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DisplayName("格式符号")]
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

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x0600420B RID: 16907 RVA: 0x001C1602 File Offset: 0x001BF802
		// (set) Token: 0x0600420C RID: 16908 RVA: 0x001C160A File Offset: 0x001BF80A
		[DisplayName("中文输入")]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x0600420D RID: 16909 RVA: 0x001C1613 File Offset: 0x001BF813
		// (set) Token: 0x0600420E RID: 16910 RVA: 0x001C1620 File Offset: 0x001BF820
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		[DefaultValue(32767)]
		[DisplayName("最大长度")]
		[Category("输入控制")]
		[Description("允许用户输入的最大字符数。")]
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

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x001C162E File Offset: 0x001BF82E
		// (set) Token: 0x06004210 RID: 16912 RVA: 0x001C1636 File Offset: 0x001BF836
		[o_oo_oOo__(8.0)]
		[MergableProperty(true)]
		[DefaultValue(false)]
		[DisplayName("删除前空格")]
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

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x001C163F File Offset: 0x001BF83F
		// (set) Token: 0x06004212 RID: 16914 RVA: 0x001C1647 File Offset: 0x001BF847
		[o_oo_oOo__(9.0)]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[DisplayName("删除尾空格")]
		[Category("输入控制")]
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

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06004213 RID: 16915 RVA: 0x001C1650 File Offset: 0x001BF850
		// (set) Token: 0x06004214 RID: 16916 RVA: 0x001C165D File Offset: 0x001BF85D
		[o_oo_oOo__(10.0)]
		[DisplayName("大小写转换")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("输入控制")]
		[Description("否在字符键入时修改其大小写格式。")]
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

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06004215 RID: 16917 RVA: 0x001C166B File Offset: 0x001BF86B
		// (set) Token: 0x06004216 RID: 16918 RVA: 0x001C1678 File Offset: 0x001BF878
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("初始光标位置")]
		[Category("输入控制")]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06004217 RID: 16919 RVA: 0x001C1686 File Offset: 0x001BF886
		// (set) Token: 0x06004218 RID: 16920 RVA: 0x001C168E File Offset: 0x001BF88E
		[Description("选择不同项目后执行。")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.1)]
		[o_00__("0937")]
		[O0_O0O(true)]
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

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06004219 RID: 16921 RVA: 0x001C1697 File Offset: 0x001BF897
		// (set) Token: 0x0600421A RID: 16922 RVA: 0x001C169F File Offset: 0x001BF89F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0768")]
		[Category("事件")]
		[Description("内容改变后执行")]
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

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x0600421B RID: 16923 RVA: 0x001C16A8 File Offset: 0x001BF8A8
		// (set) Token: 0x0600421C RID: 16924 RVA: 0x001C16B0 File Offset: 0x001BF8B0
		[o_00__("0938")]
		[Description("格式化列表项目显示值的时候执行！")]
		[Category("事件")]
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

		// Token: 0x04001B06 RID: 6918
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001B07 RID: 6919
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B08 RID: 6920
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B09 RID: 6921
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B0A RID: 6922
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B0B RID: 6923
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B0C RID: 6924
		private char <<EMPTY_NAME>>;

		// Token: 0x04001B0D RID: 6925
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B0E RID: 6926
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B0F RID: 6927
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B10 RID: 6928
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B11 RID: 6929
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B12 RID: 6930
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B13 RID: 6931
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B14 RID: 6932
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B15 RID: 6933
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B16 RID: 6934
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B17 RID: 6935
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B18 RID: 6936
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B19 RID: 6937
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B1A RID: 6938
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B1B RID: 6939
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B1C RID: 6940
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B1D RID: 6941
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B1E RID: 6942
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B1F RID: 6943
		private bool <<EMPTY_NAME>>;
	}
}
