using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200041B RID: 1051
	internal class NumericComboBoxProperty : ControlPropertyBase
	{
		// Token: 0x060046A4 RID: 18084 RVA: 0x001F323B File Offset: 0x001F143B
		public NumericComboBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oo0O0Oo00.0. = (C1DropDownControl)A_0.ChildControl;
			this.Oo0O0Oo00.0..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x060046A5 RID: 18085 RVA: 0x001F3261 File Offset: 0x001F1461
		// (set) Token: 0x060046A6 RID: 18086 RVA: 0x001F3269 File Offset: 0x001F1469
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(false)]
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
					this.Oo0O0Oo00.0..Text = value;
				}
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x060046A7 RID: 18087 RVA: 0x001F3291 File Offset: 0x001F1491
		// (set) Token: 0x060046A8 RID: 18088 RVA: 0x001F329C File Offset: 0x001F149C
		[MergableProperty(true)]
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		[DisplayName("初始值")]
		public string Value
		{
			get
			{
				return this.o.ooO0_.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.o.ooO0_. = "";
					return;
				}
				decimal num = 0m;
				if (decimal.TryParse(value, out num))
				{
					this.o.ooO0_. = value;
				}
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x060046A9 RID: 18089 RVA: 0x001F32DC File Offset: 0x001F14DC
		// (set) Token: 0x060046AA RID: 18090 RVA: 0x001F32E4 File Offset: 0x001F14E4
		[DisplayName("绑定到")]
		[MergableProperty(false)]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		public string BindingField
		{
			get
			{
				return this.o0O.o_oo_00_Oo.;
			}
			set
			{
				this.o0O.o_oo_00_Oo. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.Oo0O0Oo00.0..Text = value;
					return;
				}
				this.Oo0O0Oo00.0..Text = this.Name;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x060046AB RID: 18091 RVA: 0x001F331A File Offset: 0x001F151A
		// (set) Token: 0x060046AC RID: 18092 RVA: 0x001F3322 File Offset: 0x001F1522
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Description("禁止用户修改。")]
		[MergableProperty(true)]
		[Category("基本")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.Oo0O0Oo00.0.;
			}
			set
			{
				this.Oo0O0Oo00.0. = value;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x060046AD RID: 18093 RVA: 0x001F332C File Offset: 0x001F152C
		// (set) Token: 0x060046AE RID: 18094 RVA: 0x001F333A File Offset: 0x001F153A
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

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x060046AF RID: 18095 RVA: 0x001F333C File Offset: 0x001F153C
		// (set) Token: 0x060046B0 RID: 18096 RVA: 0x001F334E File Offset: 0x001F154E
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
		[DefaultValue("(default)")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.Oo0O0Oo00.0.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.Oo0O0Oo00.0.
				});
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x060046B1 RID: 18097 RVA: 0x001F336A File Offset: 0x001F156A
		// (set) Token: 0x060046B2 RID: 18098 RVA: 0x001F3377 File Offset: 0x001F1577
		[o_oo_oOo__(0.2)]
		[DisplayName("边框样式")]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(2)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.Oo0O0Oo00.0..BorderStyle;
			}
			set
			{
				this.Oo0O0Oo00.0..BorderStyle = value;
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x060046B3 RID: 18099 RVA: 0x001F3385 File Offset: 0x001F1585
		// (set) Token: 0x060046B4 RID: 18100 RVA: 0x001F3392 File Offset: 0x001F1592
		[o_oo_oOo__(0.41)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(-10197916)]
		[DisplayName("边框颜色")]
		public Color BorderColor
		{
			get
			{
				return this.Oo0O0Oo00.0..BorderColor;
			}
			set
			{
				this.Oo0O0Oo00.0..BorderColor = value;
				if (this.Oo0O0Oo00.0..BorderStyle != BorderStyle.FixedSingle)
				{
					this.Oo0O0Oo00.0..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060046B5 RID: 18101 RVA: 0x001F33BA File Offset: 0x001F15BA
		// (set) Token: 0x060046B6 RID: 18102 RVA: 0x001F33C7 File Offset: 0x001F15C7
		[DisplayName("文本位置")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("外观")]
		[o_oo_oOo__(1.0)]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.Oo0O0Oo00.0..TextAlign;
			}
			set
			{
				this.Oo0O0Oo00.0..TextAlign = value;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060046B7 RID: 18103 RVA: 0x001F33D5 File Offset: 0x001F15D5
		// (set) Token: 0x060046B8 RID: 18104 RVA: 0x001F33DD File Offset: 0x001F15DD
		[Category("输入控制")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.1)]
		[DisplayName("格式符号")]
		public string FormatString
		{
			get
			{
				return this.Oo0O0Oo00.0.;
			}
			set
			{
				this.Oo0O0Oo00.0. = value;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060046B9 RID: 18105 RVA: 0x001F33E6 File Offset: 0x001F15E6
		// (set) Token: 0x060046BA RID: 18106 RVA: 0x001F33F3 File Offset: 0x001F15F3
		[DisplayName("微调按钮")]
		[DefaultValue(true)]
		[o_oo_oOo__(2.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		public bool ShowUpDownButtons
		{
			get
			{
				return this.Oo0O0Oo00.0..ShowUpDownButtons;
			}
			set
			{
				this.Oo0O0Oo00.0..ShowUpDownButtons = value;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060046BB RID: 18107 RVA: 0x001F3401 File Offset: 0x001F1601
		// (set) Token: 0x060046BC RID: 18108 RVA: 0x001F340E File Offset: 0x001F160E
		[DisplayName("下拉按钮")]
		[o_oo_oOo__(3.0)]
		[Category("输入控制")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		public bool ShowDropDownButton
		{
			get
			{
				return this.Oo0O0Oo00.0..ShowDropDownButton;
			}
			set
			{
				this.Oo0O0Oo00.0..ShowDropDownButton = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060046BD RID: 18109 RVA: 0x001F341C File Offset: 0x001F161C
		// (set) Token: 0x060046BE RID: 18110 RVA: 0x001F3424 File Offset: 0x001F1624
		[o_oo_oOo__(4.0)]
		[Description("单击微调按钮时，增加或减少的值。")]
		[MergableProperty(true)]
		[DefaultValue(1)]
		[Category("输入控制")]
		[DisplayName("微调增量")]
		public int Increment
		{
			get
			{
				return this.Oo0O0Oo00.0.;
			}
			set
			{
				this.Oo0O0Oo00.0. = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060046BF RID: 18111 RVA: 0x001F342D File Offset: 0x001F162D
		// (set) Token: 0x060046C0 RID: 18112 RVA: 0x001F3435 File Offset: 0x001F1635
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_00__("0768")]
		[Description("文本改变后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString TextChanged
		{
			get
			{
				return this.Oo0O0Oo00.0.;
			}
			set
			{
				this.Oo0O0Oo00.0. = value;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060046C1 RID: 18113 RVA: 0x001F343E File Offset: 0x001F163E
		// (set) Token: 0x060046C2 RID: 18114 RVA: 0x001F3446 File Offset: 0x001F1646
		[Category("事件")]
		[Description("值改变后执行")]
		[o_00__("0769")]
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.o0O.o_oo_00_Oo.;
			}
			set
			{
				this.o0O.o_oo_00_Oo. = value;
			}
		}

		// Token: 0x04001C90 RID: 7312
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001C91 RID: 7313
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C92 RID: 7314
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C93 RID: 7315
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C94 RID: 7316
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C95 RID: 7317
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C96 RID: 7318
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C97 RID: 7319
		private EventString <<EMPTY_NAME>>;
	}
}
