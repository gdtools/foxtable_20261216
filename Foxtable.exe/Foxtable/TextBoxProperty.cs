using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C0 RID: 704
	internal class TextBoxProperty : ControlPropertyBase
	{
		// Token: 0x0600266D RID: 9837 RVA: 0x0011B017 File Offset: 0x00119217
		public TextBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o___.0_. = true;
			this.O_oO_o_o.__0O. = (C1TextBox)A_0.ChildControl;
			this.O_oO_o_o.__0O..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x0011B044 File Offset: 0x00119244
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x0011B04C File Offset: 0x0011924C
		[Category("基本")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(false)]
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
					this.O_oO_o_o.__0O..Text = value;
				}
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x0011B074 File Offset: 0x00119274
		// (set) Token: 0x06002671 RID: 9841 RVA: 0x0011B081 File Offset: 0x00119281
		[DisplayName("多行文本")]
		[o_oo_oOo__(6.0)]
		[MergableProperty(true)]
		[Category("输入控制")]
		public bool MultiLine
		{
			get
			{
				return this.O_oO_o_o.__0O..Multiline;
			}
			set
			{
				if (this.O_oO_o_o.__0O..Multiline != value)
				{
					this.O_oO_o_o.__0O..Multiline = value;
					if (value)
					{
						this.VeticalAlign = VerticalAlignEnum.Top;
					}
				}
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002672 RID: 9842 RVA: 0x0011B0A7 File Offset: 0x001192A7
		// (set) Token: 0x06002673 RID: 9843 RVA: 0x0011B0AF File Offset: 0x001192AF
		[Category("基本")]
		[DefaultValue("")]
		[Editor(typeof(Oo__o0_), typeof(UITypeEditor))]
		[o_oo_oOo__(2.2)]
		[DisplayName("初始值")]
		[MergableProperty(true)]
		public string Value
		{
			get
			{
				return this.O_OO_oo.0.;
			}
			set
			{
				this.O_OO_oo.0. = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06002674 RID: 9844 RVA: 0x0011B0B8 File Offset: 0x001192B8
		// (set) Token: 0x06002675 RID: 9845 RVA: 0x0011B0C0 File Offset: 0x001192C0
		[DisplayName("绑定到")]
		[DefaultValue("")]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		public string BindingField
		{
			get
			{
				return this.oO.O_oo0OOo_oo.;
			}
			set
			{
				this.oO.O_oo0OOo_oo. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O_oO_o_o.__0O..Text = value;
					return;
				}
				this.O_oO_o_o.__0O..Text = this.Name;
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x0011B0F6 File Offset: 0x001192F6
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x0011B0FE File Offset: 0x001192FE
		[DefaultValue(0)]
		[Category("基本")]
		[DisplayName("只读")]
		[o_oo_oOo__(2.3)]
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.oO.O_oo0OOo_oo.;
			}
			set
			{
				this.oO.O_oo0OOo_oo. = value;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x0011B108 File Offset: 0x00119308
		// (set) Token: 0x06002679 RID: 9849 RVA: 0x0011B116 File Offset: 0x00119316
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

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x0011B118 File Offset: 0x00119318
		// (set) Token: 0x0600267B RID: 9851 RVA: 0x0011B12A File Offset: 0x0011932A
		[Category("外观")]
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O_oO_o_o.__0O.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O_oO_o_o.__0O.
				});
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x0600267C RID: 9852 RVA: 0x0011B146 File Offset: 0x00119346
		// (set) Token: 0x0600267D RID: 9853 RVA: 0x0011B153 File Offset: 0x00119353
		[DisplayName("水平对齐")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("外观")]
		[o_oo_oOo__(1.1)]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O_oO_o_o.__0O..TextAlign;
			}
			set
			{
				this.O_oO_o_o.__0O..TextAlign = value;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x0600267E RID: 9854 RVA: 0x0011B161 File Offset: 0x00119361
		// (set) Token: 0x0600267F RID: 9855 RVA: 0x0011B16E File Offset: 0x0011936E
		[o_oo_oOo__(1.2)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("垂直对齐")]
		[Category("外观")]
		public VerticalAlignEnum VeticalAlign
		{
			get
			{
				return this.O_oO_o_o.__0O..VerticalAlign;
			}
			set
			{
				this.O_oO_o_o.__0O..VerticalAlign = value;
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002680 RID: 9856 RVA: 0x0011B17C File Offset: 0x0011937C
		// (set) Token: 0x06002681 RID: 9857 RVA: 0x0011B189 File Offset: 0x00119389
		[DisplayName("滚动条")]
		[o_oo_oOo__(1.3)]
		[Category("外观")]
		[MergableProperty(true)]
		public ScrollBars ScrollBars
		{
			get
			{
				return this.O_oO_o_o.__0O..ScrollBars;
			}
			set
			{
				this.O_oO_o_o.__0O..ScrollBars = value;
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06002682 RID: 9858 RVA: 0x0011B197 File Offset: 0x00119397
		// (set) Token: 0x06002683 RID: 9859 RVA: 0x0011B1A4 File Offset: 0x001193A4
		[Category("外观")]
		[DefaultValue(1)]
		[o_oo_oOo__(0.4)]
		[MergableProperty(true)]
		[DisplayName("边框样式")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O_oO_o_o.__0O..BorderStyle;
			}
			set
			{
				this.O_oO_o_o.__0O..BorderStyle = value;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06002684 RID: 9860 RVA: 0x0011B1B2 File Offset: 0x001193B2
		// (set) Token: 0x06002685 RID: 9861 RVA: 0x0011B1BF File Offset: 0x001193BF
		[DefaultValue(-10197916)]
		[DisplayName("边框颜色")]
		[Category("外观")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.41)]
		public Color BorderColor
		{
			get
			{
				return this.O_oO_o_o.__0O..BorderColor;
			}
			set
			{
				this.O_oO_o_o.__0O..BorderColor = value;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06002686 RID: 9862 RVA: 0x0011B1CD File Offset: 0x001193CD
		// (set) Token: 0x06002687 RID: 9863 RVA: 0x0011B1DA File Offset: 0x001193DA
		[Category("输入控制")]
		[o_oo_oOo__(1.0)]
		[Description("用于屏蔽输入内容的密码字符。")]
		[MergableProperty(true)]
		[DisplayName("密码字符")]
		public char PasswordChar
		{
			get
			{
				return this.O_oO_o_o.__0O..PasswordChar;
			}
			set
			{
				this.O_oO_o_o.__0O..PasswordChar = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06002688 RID: 9864 RVA: 0x0011B1E8 File Offset: 0x001193E8
		// (set) Token: 0x06002689 RID: 9865 RVA: 0x0011B1F0 File Offset: 0x001193F0
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("输入掩码")]
		[Category("输入控制")]
		public string EditMask
		{
			get
			{
				return this.OOo.O_.;
			}
			set
			{
				this.OOo.O_. = value;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x0011B1F9 File Offset: 0x001193F9
		// (set) Token: 0x0600268B RID: 9867 RVA: 0x0011B201 File Offset: 0x00119401
		[o_oo_oOo__(2.1)]
		[MergableProperty(true)]
		[Category("输入控制")]
		[DisplayName("格式符号")]
		public string FormatString
		{
			get
			{
				return this.o.0Ooo0o_0O.;
			}
			set
			{
				this.o.0Ooo0o_0O. = value;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x0600268C RID: 9868 RVA: 0x0011B20A File Offset: 0x0011940A
		// (set) Token: 0x0600268D RID: 9869 RVA: 0x0011B212 File Offset: 0x00119412
		[DisplayName("中文输入")]
		[o_oo_oOo__(3.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public BooleanEnum ImeMode
		{
			get
			{
				return this.o___.0_.;
			}
			set
			{
				this.o___.0_. = value;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x0011B21B File Offset: 0x0011941B
		// (set) Token: 0x0600268F RID: 9871 RVA: 0x0011B228 File Offset: 0x00119428
		[o_oo_oOo__(5.0)]
		[Category("输入控制")]
		[Description("允许用户输入的最大字符数。")]
		[DefaultValue(32767)]
		[MergableProperty(true)]
		[DisplayName("最大长度")]
		public int MaxLength
		{
			get
			{
				return this.O_oO_o_o.__0O..MaxLength;
			}
			set
			{
				this.O_oO_o_o.__0O..MaxLength = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002690 RID: 9872 RVA: 0x0011B236 File Offset: 0x00119436
		// (set) Token: 0x06002691 RID: 9873 RVA: 0x0011B243 File Offset: 0x00119443
		[MergableProperty(true)]
		[DisplayName("自动换行")]
		[DefaultValue(true)]
		[o_oo_oOo__(7.0)]
		[Category("输入控制")]
		public bool WordWrap
		{
			get
			{
				return this.O_oO_o_o.__0O..WordWrap;
			}
			set
			{
				this.O_oO_o_o.__0O..WordWrap = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002692 RID: 9874 RVA: 0x0011B251 File Offset: 0x00119451
		// (set) Token: 0x06002693 RID: 9875 RVA: 0x0011B259 File Offset: 0x00119459
		[o_oo_oOo__(8.0)]
		[DisplayName("删除前空格")]
		[Category("输入控制")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		public bool TrimStart
		{
			get
			{
				return this.oO.O_oo0OOo_oo.;
			}
			set
			{
				this.oO.O_oo0OOo_oo. = value;
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x0011B262 File Offset: 0x00119462
		// (set) Token: 0x06002695 RID: 9877 RVA: 0x0011B26A File Offset: 0x0011946A
		[o_oo_oOo__(9.0)]
		[DisplayName("删除尾空格")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[Category("输入控制")]
		public bool TrimEnd
		{
			get
			{
				return this.o___.0_.;
			}
			set
			{
				this.o___.0_. = value;
			}
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x0011B273 File Offset: 0x00119473
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x0011B280 File Offset: 0x00119480
		[DisplayName("大小写转换")]
		[DefaultValue(0)]
		[o_oo_oOo__(10.0)]
		[Category("输入控制")]
		[Description("否在字符键入时修改其大小写格式。")]
		[MergableProperty(true)]
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O_oO_o_o.__0O..CharacterCasing;
			}
			set
			{
				this.O_oO_o_o.__0O..CharacterCasing = value;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x0011B28E File Offset: 0x0011948E
		// (set) Token: 0x06002699 RID: 9881 RVA: 0x0011B29B File Offset: 0x0011949B
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("初始光标位置")]
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O_oO_o_o.__0O..InitialSelection;
			}
			set
			{
				this.O_oO_o_o.__0O..InitialSelection = value;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x0011B2A9 File Offset: 0x001194A9
		// (set) Token: 0x0600269B RID: 9883 RVA: 0x0011B2B1 File Offset: 0x001194B1
		[o_00__("0769")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("值改变后执行")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.O_OO_oo.0.;
			}
			set
			{
				this.O_OO_oo.0. = value;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x0011B2BA File Offset: 0x001194BA
		// (set) Token: 0x0600269D RID: 9885 RVA: 0x0011B2C2 File Offset: 0x001194C2
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0768")]
		[o_oo_oOo__(0.2)]
		[Description("文本改变后执行")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString TextChanged
		{
			get
			{
				return this.oO.O_oo0OOo_oo.;
			}
			set
			{
				this.oO.O_oo0OOo_oo. = value;
			}
		}

		// Token: 0x04000FE5 RID: 4069
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000FE6 RID: 4070
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000FE7 RID: 4071
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000FE8 RID: 4072
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FE9 RID: 4073
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FEA RID: 4074
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FEB RID: 4075
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FEC RID: 4076
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FED RID: 4077
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FEE RID: 4078
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000FEF RID: 4079
		private EventString <<EMPTY_NAME>>;
	}
}
