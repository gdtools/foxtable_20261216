using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000403 RID: 1027
	internal class DateTimePickerProperty : ControlPropertyBase
	{
		// Token: 0x060042B3 RID: 17075 RVA: 0x001C211D File Offset: 0x001C031D
		public DateTimePickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00O.O0oooO0o_. = new Size(1, 1);
			this.o0Oo0.OO__0O. = (C1DropDownControl)A_0.ChildControl;
			this.o0Oo0.OO__0O..ShowUpDownButtons = false;
			this.o0Oo0.OO__0O..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x060042B4 RID: 17076 RVA: 0x001C215C File Offset: 0x001C035C
		// (set) Token: 0x060042B5 RID: 17077 RVA: 0x001C2164 File Offset: 0x001C0364
		[MergableProperty(false)]
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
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
					this.o0Oo0.OO__0O..Text = value;
				}
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x060042B6 RID: 17078 RVA: 0x001C218C File Offset: 0x001C038C
		// (set) Token: 0x060042B7 RID: 17079 RVA: 0x001C2194 File Offset: 0x001C0394
		[MergableProperty(true)]
		[DisplayName("初始值")]
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		public DateTime Value
		{
			get
			{
				return this.o0Oo0.OO__0O.;
			}
			set
			{
				this.o0Oo0.OO__0O. = value;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x060042B8 RID: 17080 RVA: 0x001C219D File Offset: 0x001C039D
		// (set) Token: 0x060042B9 RID: 17081 RVA: 0x001C21A5 File Offset: 0x001C03A5
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[Category("基本")]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.o00O.O0oooO0o_.;
			}
			set
			{
				this.o00O.O0oooO0o_. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.o0Oo0.OO__0O..Text = value;
					return;
				}
				this.o0Oo0.OO__0O..Text = this.Name;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x060042BA RID: 17082 RVA: 0x001C21DB File Offset: 0x001C03DB
		// (set) Token: 0x060042BB RID: 17083 RVA: 0x001C21E3 File Offset: 0x001C03E3
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("基本")]
		[o_oo_oOo__(2.3)]
		[Description("禁止用户修改。")]
		[DisplayName("只读")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.o0Oo0.OO__0O.;
			}
			set
			{
				this.o0Oo0.OO__0O. = value;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x001C21EC File Offset: 0x001C03EC
		// (set) Token: 0x060042BD RID: 17085 RVA: 0x001C21F4 File Offset: 0x001C03F4
		[DisplayName("日期时间格式")]
		[Category("基本")]
		[o_oo_oOo__(20.0)]
		[DefaultValue(0)]
		public DateTimeFormatEnum DateTimeFormat
		{
			get
			{
				return this.o00O.O0oooO0o_.;
			}
			set
			{
				this.o00O.O0oooO0o_. = value;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x060042BE RID: 17086 RVA: 0x001C2200 File Offset: 0x001C0400
		// (set) Token: 0x060042BF RID: 17087 RVA: 0x001C220E File Offset: 0x001C040E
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

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x060042C0 RID: 17088 RVA: 0x001C2210 File Offset: 0x001C0410
		// (set) Token: 0x060042C1 RID: 17089 RVA: 0x001C2222 File Offset: 0x001C0422
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[DisplayName("样式")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o0Oo0.OO__0O.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o0Oo0.OO__0O.
				});
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x001C223E File Offset: 0x001C043E
		// (set) Token: 0x060042C3 RID: 17091 RVA: 0x001C224B File Offset: 0x001C044B
		[DisplayName("文本位置")]
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.o0Oo0.OO__0O..TextAlign;
			}
			set
			{
				this.o0Oo0.OO__0O..TextAlign = value;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x001C2259 File Offset: 0x001C0459
		// (set) Token: 0x060042C5 RID: 17093 RVA: 0x001C2266 File Offset: 0x001C0466
		[DisplayName("边框样式")]
		[DefaultValue(2)]
		[o_oo_oOo__(0.2)]
		[Category("外观")]
		[MergableProperty(true)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o0Oo0.OO__0O..BorderStyle;
			}
			set
			{
				this.o0Oo0.OO__0O..BorderStyle = value;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x060042C6 RID: 17094 RVA: 0x001C2274 File Offset: 0x001C0474
		// (set) Token: 0x060042C7 RID: 17095 RVA: 0x001C2281 File Offset: 0x001C0481
		[DefaultValue(-10197916)]
		[MergableProperty(true)]
		[o_oo_oOo__(0.41)]
		[DisplayName("边框颜色")]
		[Category("外观")]
		public Color BorderColor
		{
			get
			{
				return this.o0Oo0.OO__0O..BorderColor;
			}
			set
			{
				this.o0Oo0.OO__0O..BorderColor = value;
				if (this.o0Oo0.OO__0O..BorderStyle != BorderStyle.FixedSingle)
				{
					this.o0Oo0.OO__0O..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x060042C8 RID: 17096 RVA: 0x001C22A9 File Offset: 0x001C04A9
		// (set) Token: 0x060042C9 RID: 17097 RVA: 0x001C22B6 File Offset: 0x001C04B6
		[MergableProperty(true)]
		[DisplayName("下拉按钮")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(true)]
		[Category("输入控制")]
		public bool ShowDropDownButton
		{
			get
			{
				return this.o0Oo0.OO__0O..ShowDropDownButton;
			}
			set
			{
				this.o0Oo0.OO__0O..ShowDropDownButton = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x060042CA RID: 17098 RVA: 0x001C22C4 File Offset: 0x001C04C4
		// (set) Token: 0x060042CB RID: 17099 RVA: 0x001C22CC File Offset: 0x001C04CC
		[DefaultValue(false)]
		[DisplayName("显示周数")]
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[Category("输入控制")]
		public bool ShowWeekNumbers
		{
			get
			{
				return this.o0Oo0.OO__0O.;
			}
			set
			{
				this.o0Oo0.OO__0O. = value;
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x060042CC RID: 17100 RVA: 0x001C22D5 File Offset: 0x001C04D5
		// (set) Token: 0x060042CD RID: 17101 RVA: 0x001C22DD File Offset: 0x001C04DD
		[DisplayName("日历维数")]
		[MergableProperty(true)]
		[Category("输入控制")]
		[o_oo_oOo__(5.0)]
		public Size CalendarDimensions
		{
			get
			{
				return this.o00O.O0oooO0o_.;
			}
			set
			{
				value.Width = Math.Max(1, Math.Min(6, value.Width));
				value.Height = Math.Max(1, Math.Min(6, value.Height));
				this.o00O.O0oooO0o_. = value;
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x060042CE RID: 17102 RVA: 0x001C231A File Offset: 0x001C051A
		// (set) Token: 0x060042CF RID: 17103 RVA: 0x001C2322 File Offset: 0x001C0522
		[Category("事件")]
		[o_00__("0768")]
		[o_oo_oOo__(0.1)]
		[Description("文本改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString TextChanged
		{
			get
			{
				return this.o0Oo0.OO__0O.;
			}
			set
			{
				this.o0Oo0.OO__0O. = value;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x001C232B File Offset: 0x001C052B
		// (set) Token: 0x060042D1 RID: 17105 RVA: 0x001C2333 File Offset: 0x001C0533
		[Category("事件")]
		[Description("值改变后执行")]
		[o_oo_oOo__(0.2)]
		[o_00__("0769")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.O_._OO_O.;
			}
			set
			{
				this.O_._OO_O. = value;
			}
		}

		// Token: 0x04001B4F RID: 6991
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001B50 RID: 6992
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B51 RID: 6993
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B52 RID: 6994
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001B53 RID: 6995
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B54 RID: 6996
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B55 RID: 6997
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B56 RID: 6998
		private Size <<EMPTY_NAME>>;

		// Token: 0x04001B57 RID: 6999
		private DateTimeFormatEnum <<EMPTY_NAME>>;
	}
}
