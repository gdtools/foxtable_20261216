using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C4 RID: 708
	internal class TimeSpanBoxProperty : ControlPropertyBase
	{
		// Token: 0x060026C7 RID: 9927 RVA: 0x0011B5D4 File Offset: 0x001197D4
		public TimeSpanBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00.oo_. = (C1TextBox)A_0.ChildControl;
			this.o00.oo_..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x0011B5FA File Offset: 0x001197FA
		// (set) Token: 0x060026C9 RID: 9929 RVA: 0x0011B602 File Offset: 0x00119802
		[MergableProperty(false)]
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
					this.o00.oo_..Text = value;
				}
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x0011B62A File Offset: 0x0011982A
		// (set) Token: 0x060026CB RID: 9931 RVA: 0x0011B632 File Offset: 0x00119832
		[MergableProperty(true)]
		[o_oo_oOo__(2.2)]
		[DisplayName("初始值")]
		[Category("基本")]
		[DefaultValue("")]
		public string Value
		{
			get
			{
				return this.O.o00o.;
			}
			set
			{
				this.O.o00o. = value;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x0011B63B File Offset: 0x0011983B
		// (set) Token: 0x060026CD RID: 9933 RVA: 0x0011B643 File Offset: 0x00119843
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.1)]
		[DefaultValue("")]
		[Category("基本")]
		[MergableProperty(true)]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.o00.oo_..Text = value;
					return;
				}
				this.o00.oo_..Text = this.Name;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x0011B679 File Offset: 0x00119879
		// (set) Token: 0x060026CF RID: 9935 RVA: 0x0011B681 File Offset: 0x00119881
		[Category("基本")]
		[o_oo_oOo__(2.3)]
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[DisplayName("只读")]
		[DefaultValue(0)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x0011B68C File Offset: 0x0011988C
		// (set) Token: 0x060026D1 RID: 9937 RVA: 0x0011B69A File Offset: 0x0011989A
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

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x0011B69C File Offset: 0x0011989C
		// (set) Token: 0x060026D3 RID: 9939 RVA: 0x0011B6AE File Offset: 0x001198AE
		[Category("外观")]
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o00.oo_.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o00.oo_.
				});
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x0011B6CA File Offset: 0x001198CA
		// (set) Token: 0x060026D5 RID: 9941 RVA: 0x0011B6D7 File Offset: 0x001198D7
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(1.0)]
		[DisplayName("文本位置")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.o00.oo_..TextAlign;
			}
			set
			{
				this.o00.oo_..TextAlign = value;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x0011B6E5 File Offset: 0x001198E5
		// (set) Token: 0x060026D7 RID: 9943 RVA: 0x0011B6F2 File Offset: 0x001198F2
		[DefaultValue(2)]
		[MergableProperty(true)]
		[DisplayName("边框样式")]
		[o_oo_oOo__(0.4)]
		[Category("外观")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o00.oo_..BorderStyle;
			}
			set
			{
				this.o00.oo_..BorderStyle = value;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x0011B700 File Offset: 0x00119900
		// (set) Token: 0x060026D9 RID: 9945 RVA: 0x0011B70D File Offset: 0x0011990D
		[Category("外观")]
		[o_oo_oOo__(0.41)]
		[DefaultValue(-10197916)]
		[MergableProperty(true)]
		[DisplayName("边框颜色")]
		public Color BorderColor
		{
			get
			{
				return this.o00.oo_..BorderColor;
			}
			set
			{
				this.o00.oo_..BorderColor = value;
				if (this.o00.oo_..BorderStyle != BorderStyle.FixedSingle)
				{
					this.o00.oo_..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x0011B735 File Offset: 0x00119935
		// (set) Token: 0x060026DB RID: 9947 RVA: 0x0011B73D File Offset: 0x0011993D
		[MergableProperty(true)]
		[DisplayName("输入掩码")]
		[Category("输入控制")]
		[o_oo_oOo__(2.0)]
		public string EditMask
		{
			get
			{
				return this.OO.o___o.;
			}
			set
			{
				this.OO.o___o. = value;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x0011B746 File Offset: 0x00119946
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x0011B753 File Offset: 0x00119953
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("初始光标位置")]
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.o00.oo_..InitialSelection;
			}
			set
			{
				this.o00.oo_..InitialSelection = value;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x0011B761 File Offset: 0x00119961
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x0011B769 File Offset: 0x00119969
		[o_00__("0769")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("值改变后执行")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.O.o00o.;
			}
			set
			{
				this.O.o00o. = value;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0011B772 File Offset: 0x00119972
		// (set) Token: 0x060026E1 RID: 9953 RVA: 0x0011B77A File Offset: 0x0011997A
		[Category("事件")]
		[o_00__("0768")]
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("文本改变后执行")]
		[O0_O0O(true)]
		public EventString TextChanged
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x04000FF8 RID: 4088
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000FF9 RID: 4089
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000FFA RID: 4090
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FFB RID: 4091
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FFC RID: 4092
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FFD RID: 4093
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000FFE RID: 4094
		private EventString <<EMPTY_NAME>>;
	}
}
