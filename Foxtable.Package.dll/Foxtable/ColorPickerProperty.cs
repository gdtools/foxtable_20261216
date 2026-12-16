using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200017C RID: 380
	internal class ColorPickerProperty : ControlPropertyBase
	{
		// Token: 0x060011BF RID: 4543 RVA: 0x0006E4D8 File Offset: 0x0006C6D8
		internal ColorPickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_.__ooOO0. = (C1ColorPicker)A_0.ChildControl;
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0006E4F2 File Offset: 0x0006C6F2
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x0006E4FF File Offset: 0x0006C6FF
		[DisplayName("默认颜色")]
		[MergableProperty(false)]
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		public Color Color
		{
			get
			{
				return this.oOO_.__ooOO0..Color;
			}
			set
			{
				this.oOO_.__ooOO0..Color = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0006E50D File Offset: 0x0006C70D
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x0006E515 File Offset: 0x0006C715
		[MergableProperty(true)]
		[DisplayName("只读")]
		[Description("是否禁止用户修改。")]
		[o_oo_oOo__(2.3)]
		[DefaultValue(0)]
		[Category("基本")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0006E51E File Offset: 0x0006C71E
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x0006E526 File Offset: 0x0006C726
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.1)]
		[DefaultValue("")]
		[DisplayName("绑定到")]
		[MergableProperty(true)]
		public string BindingField
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.oOO_.__ooOO0..Text = value;
					return;
				}
				this.oOO_.__ooOO0..Text = this.Name;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0006E55C File Offset: 0x0006C75C
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x0006E56A File Offset: 0x0006C76A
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

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0006E56C File Offset: 0x0006C76C
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x0006E57E File Offset: 0x0006C77E
		[DefaultValue("(default)")]
		[o_oo_oOo__(0.0)]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.oOO_.__ooOO0.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.oOO_.__ooOO0.
				});
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0006E59A File Offset: 0x0006C79A
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x0006E5A7 File Offset: 0x0006C7A7
		[MergableProperty(true)]
		[o_oo_oOo__(0.4)]
		[DefaultValue(2)]
		[Category("外观")]
		[DisplayName("边框样式")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.oOO_.__ooOO0..BorderStyle;
			}
			set
			{
				this.oOO_.__ooOO0..BorderStyle = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0006E5B5 File Offset: 0x0006C7B5
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0006E5C2 File Offset: 0x0006C7C2
		[DisplayName("边框颜色")]
		[Category("外观")]
		[DefaultValue(-10197916)]
		[MergableProperty(true)]
		[o_oo_oOo__(0.41)]
		public Color BorderColor
		{
			get
			{
				return this.oOO_.__ooOO0..BorderColor;
			}
			set
			{
				this.oOO_.__ooOO0..BorderColor = value;
				if (this.oOO_.__ooOO0..BorderStyle != BorderStyle.FixedSingle)
				{
					this.oOO_.__ooOO0..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x0006E5EA File Offset: 0x0006C7EA
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x0006E5F2 File Offset: 0x0006C7F2
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同颜色后执行")]
		[o_00__("")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		public EventString ValueChanged
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
			}
		}

		// Token: 0x040006CB RID: 1739
		private C1ColorPicker <<EMPTY_NAME>>;

		// Token: 0x040006CC RID: 1740
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006CD RID: 1741
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040006CE RID: 1742
		private string <<EMPTY_NAME>>;
	}
}
