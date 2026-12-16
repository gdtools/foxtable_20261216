using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B4 RID: 692
	internal class TimeSpanBoxProperty : ControlPropertyBase
	{
		// Token: 0x060024A3 RID: 9379 RVA: 0x000FBA44 File Offset: 0x000F9C44
		public TimeSpanBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00.oo_. = (C1TextBox)A_0.ChildControl;
			this.o00.oo_..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060024A4 RID: 9380 RVA: 0x000FBA6A File Offset: 0x000F9C6A
		// (set) Token: 0x060024A5 RID: 9381 RVA: 0x000FBA72 File Offset: 0x000F9C72
		[Category("基本")]
		[MergableProperty(false)]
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

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060024A6 RID: 9382 RVA: 0x000FBA9A File Offset: 0x000F9C9A
		// (set) Token: 0x060024A7 RID: 9383 RVA: 0x000FBAA2 File Offset: 0x000F9CA2
		[DisplayName("初始值")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.2)]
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

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060024A8 RID: 9384 RVA: 0x000FBAAB File Offset: 0x000F9CAB
		// (set) Token: 0x060024A9 RID: 9385 RVA: 0x000FBAB3 File Offset: 0x000F9CB3
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[DefaultValue("")]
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

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x000FBAE9 File Offset: 0x000F9CE9
		// (set) Token: 0x060024AB RID: 9387 RVA: 0x000FBAF1 File Offset: 0x000F9CF1
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DefaultValue(0)]
		[DisplayName("只读")]
		[Category("基本")]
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

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060024AC RID: 9388 RVA: 0x000FBAFC File Offset: 0x000F9CFC
		// (set) Token: 0x060024AD RID: 9389 RVA: 0x000FBB0A File Offset: 0x000F9D0A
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

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060024AE RID: 9390 RVA: 0x000FBB0C File Offset: 0x000F9D0C
		// (set) Token: 0x060024AF RID: 9391 RVA: 0x000FBB1E File Offset: 0x000F9D1E
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DisplayName("样式")]
		[DefaultValue("(default)")]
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

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x000FBB3A File Offset: 0x000F9D3A
		// (set) Token: 0x060024B1 RID: 9393 RVA: 0x000FBB47 File Offset: 0x000F9D47
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("文本位置")]
		[DefaultValue(0)]
		[Category("外观")]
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

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x000FBB55 File Offset: 0x000F9D55
		// (set) Token: 0x060024B3 RID: 9395 RVA: 0x000FBB62 File Offset: 0x000F9D62
		[o_oo_oOo__(0.4)]
		[DisplayName("边框样式")]
		[MergableProperty(true)]
		[DefaultValue(2)]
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

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x000FBB70 File Offset: 0x000F9D70
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x000FBB7D File Offset: 0x000F9D7D
		[o_oo_oOo__(0.41)]
		[DefaultValue(-10197916)]
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
		[Category("外观")]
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

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x000FBBA5 File Offset: 0x000F9DA5
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x000FBBAD File Offset: 0x000F9DAD
		[o_oo_oOo__(2.0)]
		[DisplayName("输入掩码")]
		[MergableProperty(true)]
		[Category("输入控制")]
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

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x000FBBB6 File Offset: 0x000F9DB6
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x000FBBC3 File Offset: 0x000F9DC3
		[DisplayName("初始光标位置")]
		[o_oo_oOo__(11.0)]
		[Category("输入控制")]
		[DefaultValue(0)]
		[MergableProperty(true)]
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

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x000FBBD1 File Offset: 0x000F9DD1
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x000FBBD9 File Offset: 0x000F9DD9
		[Category("事件")]
		[o_00__("0769")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("值改变后执行")]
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

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x000FBBE2 File Offset: 0x000F9DE2
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x000FBBEA File Offset: 0x000F9DEA
		[o_00__("0768")]
		[Description("文本改变后执行")]
		[o_oo_oOo__(0.2)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04000F13 RID: 3859
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000F14 RID: 3860
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000F15 RID: 3861
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F16 RID: 3862
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F17 RID: 3863
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F18 RID: 3864
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000F19 RID: 3865
		private EventString <<EMPTY_NAME>>;
	}
}
