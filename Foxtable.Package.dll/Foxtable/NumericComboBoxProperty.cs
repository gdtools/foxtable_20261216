using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200040B RID: 1035
	internal class NumericComboBoxProperty : ControlPropertyBase
	{
		// Token: 0x060043F5 RID: 17397 RVA: 0x001C354F File Offset: 0x001C174F
		public NumericComboBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oo0O0Oo00.0. = (C1DropDownControl)A_0.ChildControl;
			this.Oo0O0Oo00.0..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x001C3575 File Offset: 0x001C1775
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x001C357D File Offset: 0x001C177D
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[Category("基本")]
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
					this.Oo0O0Oo00.0..Text = value;
				}
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x001C35A5 File Offset: 0x001C17A5
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x001C35B0 File Offset: 0x001C17B0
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

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x001C35F0 File Offset: 0x001C17F0
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x001C35F8 File Offset: 0x001C17F8
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[DisplayName("绑定到")]
		[Category("基本")]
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

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x060043FC RID: 17404 RVA: 0x001C362E File Offset: 0x001C182E
		// (set) Token: 0x060043FD RID: 17405 RVA: 0x001C3636 File Offset: 0x001C1836
		[Description("禁止用户修改。")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Category("基本")]
		[DefaultValue(0)]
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

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x060043FE RID: 17406 RVA: 0x001C3640 File Offset: 0x001C1840
		// (set) Token: 0x060043FF RID: 17407 RVA: 0x001C364E File Offset: 0x001C184E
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

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06004400 RID: 17408 RVA: 0x001C3650 File Offset: 0x001C1850
		// (set) Token: 0x06004401 RID: 17409 RVA: 0x001C3662 File Offset: 0x001C1862
		[Category("外观")]
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[TypeConverter(typeof(oO_O_o))]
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

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06004402 RID: 17410 RVA: 0x001C367E File Offset: 0x001C187E
		// (set) Token: 0x06004403 RID: 17411 RVA: 0x001C368B File Offset: 0x001C188B
		[DisplayName("边框样式")]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x001C3699 File Offset: 0x001C1899
		// (set) Token: 0x06004405 RID: 17413 RVA: 0x001C36A6 File Offset: 0x001C18A6
		[MergableProperty(true)]
		[o_oo_oOo__(0.41)]
		[DefaultValue(-10197916)]
		[Category("外观")]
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

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06004406 RID: 17414 RVA: 0x001C36CE File Offset: 0x001C18CE
		// (set) Token: 0x06004407 RID: 17415 RVA: 0x001C36DB File Offset: 0x001C18DB
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("文本位置")]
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

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06004408 RID: 17416 RVA: 0x001C36E9 File Offset: 0x001C18E9
		// (set) Token: 0x06004409 RID: 17417 RVA: 0x001C36F1 File Offset: 0x001C18F1
		[Category("输入控制")]
		[o_oo_oOo__(1.1)]
		[DisplayName("格式符号")]
		[MergableProperty(true)]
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

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x001C36FA File Offset: 0x001C18FA
		// (set) Token: 0x0600440B RID: 17419 RVA: 0x001C3707 File Offset: 0x001C1907
		[o_oo_oOo__(2.0)]
		[DisplayName("微调按钮")]
		[Category("输入控制")]
		[DefaultValue(true)]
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

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x0600440C RID: 17420 RVA: 0x001C3715 File Offset: 0x001C1915
		// (set) Token: 0x0600440D RID: 17421 RVA: 0x001C3722 File Offset: 0x001C1922
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("下拉按钮")]
		[MergableProperty(true)]
		[Category("输入控制")]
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

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x0600440E RID: 17422 RVA: 0x001C3730 File Offset: 0x001C1930
		// (set) Token: 0x0600440F RID: 17423 RVA: 0x001C3738 File Offset: 0x001C1938
		[DisplayName("微调增量")]
		[o_oo_oOo__(4.0)]
		[Category("输入控制")]
		[Description("单击微调按钮时，增加或减少的值。")]
		[MergableProperty(true)]
		[DefaultValue(1)]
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

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06004410 RID: 17424 RVA: 0x001C3741 File Offset: 0x001C1941
		// (set) Token: 0x06004411 RID: 17425 RVA: 0x001C3749 File Offset: 0x001C1949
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
				return this.Oo0O0Oo00.0.;
			}
			set
			{
				this.Oo0O0Oo00.0. = value;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06004412 RID: 17426 RVA: 0x001C3752 File Offset: 0x001C1952
		// (set) Token: 0x06004413 RID: 17427 RVA: 0x001C375A File Offset: 0x001C195A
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
				return this.o0O.o_oo_00_Oo.;
			}
			set
			{
				this.o0O.o_oo_00_Oo. = value;
			}
		}

		// Token: 0x04001BBB RID: 7099
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001BBC RID: 7100
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BBD RID: 7101
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BBE RID: 7102
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BBF RID: 7103
		private int <<EMPTY_NAME>>;

		// Token: 0x04001BC0 RID: 7104
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BC1 RID: 7105
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BC2 RID: 7106
		private EventString <<EMPTY_NAME>>;
	}
}
