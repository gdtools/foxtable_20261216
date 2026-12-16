using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000413 RID: 1043
	internal class DateTimePickerProperty : ControlPropertyBase
	{
		// Token: 0x06004562 RID: 17762 RVA: 0x001F1E09 File Offset: 0x001F0009
		public DateTimePickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00O.O0oooO0o_. = new Size(1, 1);
			this.o0Oo0.OO__0O. = (C1DropDownControl)A_0.ChildControl;
			this.o0Oo0.OO__0O..ShowUpDownButtons = false;
			this.o0Oo0.OO__0O..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06004563 RID: 17763 RVA: 0x001F1E48 File Offset: 0x001F0048
		// (set) Token: 0x06004564 RID: 17764 RVA: 0x001F1E50 File Offset: 0x001F0050
		[Category("基本")]
		[o_oo_oOo__(1.0)]
		[DisplayName("名称")]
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
					this.o0Oo0.OO__0O..Text = value;
				}
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x001F1E78 File Offset: 0x001F0078
		// (set) Token: 0x06004566 RID: 17766 RVA: 0x001F1E80 File Offset: 0x001F0080
		[DisplayName("初始值")]
		[MergableProperty(true)]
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

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06004567 RID: 17767 RVA: 0x001F1E89 File Offset: 0x001F0089
		// (set) Token: 0x06004568 RID: 17768 RVA: 0x001F1E91 File Offset: 0x001F0091
		[MergableProperty(false)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[DisplayName("绑定到")]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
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

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06004569 RID: 17769 RVA: 0x001F1EC7 File Offset: 0x001F00C7
		// (set) Token: 0x0600456A RID: 17770 RVA: 0x001F1ECF File Offset: 0x001F00CF
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Description("禁止用户修改。")]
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

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x0600456B RID: 17771 RVA: 0x001F1ED8 File Offset: 0x001F00D8
		// (set) Token: 0x0600456C RID: 17772 RVA: 0x001F1EE0 File Offset: 0x001F00E0
		[DefaultValue(0)]
		[DisplayName("日期时间格式")]
		[o_oo_oOo__(20.0)]
		[Category("基本")]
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

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x0600456D RID: 17773 RVA: 0x001F1EEC File Offset: 0x001F00EC
		// (set) Token: 0x0600456E RID: 17774 RVA: 0x001F1EFA File Offset: 0x001F00FA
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

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x0600456F RID: 17775 RVA: 0x001F1EFC File Offset: 0x001F00FC
		// (set) Token: 0x06004570 RID: 17776 RVA: 0x001F1F0E File Offset: 0x001F010E
		[DisplayName("样式")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
		[o_oo_oOo__(0.0)]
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

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06004571 RID: 17777 RVA: 0x001F1F2A File Offset: 0x001F012A
		// (set) Token: 0x06004572 RID: 17778 RVA: 0x001F1F37 File Offset: 0x001F0137
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[DisplayName("文本位置")]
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

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06004573 RID: 17779 RVA: 0x001F1F45 File Offset: 0x001F0145
		// (set) Token: 0x06004574 RID: 17780 RVA: 0x001F1F52 File Offset: 0x001F0152
		[DefaultValue(2)]
		[MergableProperty(true)]
		[DisplayName("边框样式")]
		[Category("外观")]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06004575 RID: 17781 RVA: 0x001F1F60 File Offset: 0x001F0160
		// (set) Token: 0x06004576 RID: 17782 RVA: 0x001F1F6D File Offset: 0x001F016D
		[o_oo_oOo__(0.41)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("边框颜色")]
		[DefaultValue(-10197916)]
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

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x001F1F95 File Offset: 0x001F0195
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x001F1FA2 File Offset: 0x001F01A2
		[Category("输入控制")]
		[o_oo_oOo__(3.0)]
		[DisplayName("下拉按钮")]
		[DefaultValue(true)]
		[MergableProperty(true)]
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

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x001F1FB0 File Offset: 0x001F01B0
		// (set) Token: 0x0600457A RID: 17786 RVA: 0x001F1FB8 File Offset: 0x001F01B8
		[o_oo_oOo__(4.0)]
		[Category("输入控制")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[DisplayName("显示周数")]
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

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x001F1FC1 File Offset: 0x001F01C1
		// (set) Token: 0x0600457C RID: 17788 RVA: 0x001F1FC9 File Offset: 0x001F01C9
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("日历维数")]
		[Category("输入控制")]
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

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x0600457D RID: 17789 RVA: 0x001F2006 File Offset: 0x001F0206
		// (set) Token: 0x0600457E RID: 17790 RVA: 0x001F200E File Offset: 0x001F020E
		[Description("文本改变后执行")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[o_00__("0768")]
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

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x001F2017 File Offset: 0x001F0217
		// (set) Token: 0x06004580 RID: 17792 RVA: 0x001F201F File Offset: 0x001F021F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0769")]
		[Category("事件")]
		[o_oo_oOo__(0.2)]
		[Description("值改变后执行")]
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

		// Token: 0x04001C24 RID: 7204
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04001C25 RID: 7205
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C26 RID: 7206
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C27 RID: 7207
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001C28 RID: 7208
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C29 RID: 7209
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2A RID: 7210
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2B RID: 7211
		private Size <<EMPTY_NAME>>;

		// Token: 0x04001C2C RID: 7212
		private DateTimeFormatEnum <<EMPTY_NAME>>;
	}
}
