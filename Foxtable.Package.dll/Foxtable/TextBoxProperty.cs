using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B0 RID: 688
	internal class TextBoxProperty : ControlPropertyBase
	{
		// Token: 0x06002449 RID: 9289 RVA: 0x000FB487 File Offset: 0x000F9687
		public TextBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o___.0_. = true;
			this.O_oO_o_o.__0O. = (C1TextBox)A_0.ChildControl;
			this.O_oO_o_o.__0O..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x000FB4B4 File Offset: 0x000F96B4
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x000FB4BC File Offset: 0x000F96BC
		[o_oo_oOo__(1.0)]
		[MergableProperty(false)]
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
					this.O_oO_o_o.__0O..Text = value;
				}
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x000FB4E4 File Offset: 0x000F96E4
		// (set) Token: 0x0600244D RID: 9293 RVA: 0x000FB4F1 File Offset: 0x000F96F1
		[DisplayName("多行文本")]
		[o_oo_oOo__(6.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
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

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x000FB517 File Offset: 0x000F9717
		// (set) Token: 0x0600244F RID: 9295 RVA: 0x000FB51F File Offset: 0x000F971F
		[o_oo_oOo__(2.2)]
		[MergableProperty(true)]
		[DefaultValue("")]
		[Editor(typeof(Oo__o0_), typeof(UITypeEditor))]
		[Category("基本")]
		[DisplayName("初始值")]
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

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002450 RID: 9296 RVA: 0x000FB528 File Offset: 0x000F9728
		// (set) Token: 0x06002451 RID: 9297 RVA: 0x000FB530 File Offset: 0x000F9730
		[Category("基本")]
		[o_oo_oOo__(2.1)]
		[MergableProperty(true)]
		[DisplayName("绑定到")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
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

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x000FB566 File Offset: 0x000F9766
		// (set) Token: 0x06002453 RID: 9299 RVA: 0x000FB56E File Offset: 0x000F976E
		[DisplayName("只读")]
		[MergableProperty(true)]
		[Description("是否禁止用户修改。")]
		[Category("基本")]
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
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

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002454 RID: 9300 RVA: 0x000FB578 File Offset: 0x000F9778
		// (set) Token: 0x06002455 RID: 9301 RVA: 0x000FB586 File Offset: 0x000F9786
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

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x000FB588 File Offset: 0x000F9788
		// (set) Token: 0x06002457 RID: 9303 RVA: 0x000FB59A File Offset: 0x000F979A
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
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

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x000FB5B6 File Offset: 0x000F97B6
		// (set) Token: 0x06002459 RID: 9305 RVA: 0x000FB5C3 File Offset: 0x000F97C3
		[o_oo_oOo__(1.1)]
		[DisplayName("水平对齐")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[Category("外观")]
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

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x0600245A RID: 9306 RVA: 0x000FB5D1 File Offset: 0x000F97D1
		// (set) Token: 0x0600245B RID: 9307 RVA: 0x000FB5DE File Offset: 0x000F97DE
		[Category("外观")]
		[o_oo_oOo__(1.2)]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("垂直对齐")]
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

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x0600245C RID: 9308 RVA: 0x000FB5EC File Offset: 0x000F97EC
		// (set) Token: 0x0600245D RID: 9309 RVA: 0x000FB5F9 File Offset: 0x000F97F9
		[o_oo_oOo__(1.3)]
		[DisplayName("滚动条")]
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

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x000FB607 File Offset: 0x000F9807
		// (set) Token: 0x0600245F RID: 9311 RVA: 0x000FB614 File Offset: 0x000F9814
		[DisplayName("边框样式")]
		[DefaultValue(1)]
		[o_oo_oOo__(0.4)]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x000FB622 File Offset: 0x000F9822
		// (set) Token: 0x06002461 RID: 9313 RVA: 0x000FB62F File Offset: 0x000F982F
		[Category("外观")]
		[o_oo_oOo__(0.41)]
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
		[DefaultValue(-10197916)]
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

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x000FB63D File Offset: 0x000F983D
		// (set) Token: 0x06002463 RID: 9315 RVA: 0x000FB64A File Offset: 0x000F984A
		[o_oo_oOo__(1.0)]
		[Category("输入控制")]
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

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x000FB658 File Offset: 0x000F9858
		// (set) Token: 0x06002465 RID: 9317 RVA: 0x000FB660 File Offset: 0x000F9860
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002466 RID: 9318 RVA: 0x000FB669 File Offset: 0x000F9869
		// (set) Token: 0x06002467 RID: 9319 RVA: 0x000FB671 File Offset: 0x000F9871
		[o_oo_oOo__(2.1)]
		[DisplayName("格式符号")]
		[Category("输入控制")]
		[MergableProperty(true)]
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

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x000FB67A File Offset: 0x000F987A
		// (set) Token: 0x06002469 RID: 9321 RVA: 0x000FB682 File Offset: 0x000F9882
		[o_oo_oOo__(3.0)]
		[DisplayName("中文输入")]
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

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x000FB68B File Offset: 0x000F988B
		// (set) Token: 0x0600246B RID: 9323 RVA: 0x000FB698 File Offset: 0x000F9898
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("最大长度")]
		[Category("输入控制")]
		[Description("允许用户输入的最大字符数。")]
		[DefaultValue(32767)]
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

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x000FB6A6 File Offset: 0x000F98A6
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x000FB6B3 File Offset: 0x000F98B3
		[o_oo_oOo__(7.0)]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[DisplayName("自动换行")]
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

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x000FB6C1 File Offset: 0x000F98C1
		// (set) Token: 0x0600246F RID: 9327 RVA: 0x000FB6C9 File Offset: 0x000F98C9
		[o_oo_oOo__(8.0)]
		[MergableProperty(true)]
		[DisplayName("删除前空格")]
		[Category("输入控制")]
		[DefaultValue(false)]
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

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x000FB6D2 File Offset: 0x000F98D2
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x000FB6DA File Offset: 0x000F98DA
		[Category("输入控制")]
		[DisplayName("删除尾空格")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06002472 RID: 9330 RVA: 0x000FB6E3 File Offset: 0x000F98E3
		// (set) Token: 0x06002473 RID: 9331 RVA: 0x000FB6F0 File Offset: 0x000F98F0
		[Category("输入控制")]
		[Description("否在字符键入时修改其大小写格式。")]
		[MergableProperty(true)]
		[o_oo_oOo__(10.0)]
		[DisplayName("大小写转换")]
		[DefaultValue(0)]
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

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x000FB6FE File Offset: 0x000F98FE
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x000FB70B File Offset: 0x000F990B
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x000FB719 File Offset: 0x000F9919
		// (set) Token: 0x06002477 RID: 9335 RVA: 0x000FB721 File Offset: 0x000F9921
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0769")]
		[Category("事件")]
		[Description("值改变后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x000FB72A File Offset: 0x000F992A
		// (set) Token: 0x06002479 RID: 9337 RVA: 0x000FB732 File Offset: 0x000F9932
		[o_00__("0768")]
		[Category("事件")]
		[Description("文本改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x04000F00 RID: 3840
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000F01 RID: 3841
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000F02 RID: 3842
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000F03 RID: 3843
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F04 RID: 3844
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000F05 RID: 3845
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000F06 RID: 3846
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F07 RID: 3847
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F08 RID: 3848
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F09 RID: 3849
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000F0A RID: 3850
		private EventString <<EMPTY_NAME>>;
	}
}
