using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200017F RID: 383
	internal class FontPickerProperty : ControlPropertyBase
	{
		// Token: 0x060011FD RID: 4605 RVA: 0x0006E7D8 File Offset: 0x0006C9D8
		internal FontPickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.O000.o. = (C1FontPicker)A_0.ChildControl;
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0006E7F2 File Offset: 0x0006C9F2
		// (set) Token: 0x060011FF RID: 4607 RVA: 0x0006E7FA File Offset: 0x0006C9FA
		[o_oo_oOo__(2.3)]
		[MergableProperty(true)]
		[Description("是否禁止用户修改。")]
		[DefaultValue(0)]
		[DisplayName("只读")]
		[Category("基本")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.O000.o.;
			}
			set
			{
				this.O000.o. = value;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x0006E803 File Offset: 0x0006CA03
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x0006E80B File Offset: 0x0006CA0B
		[Category("基本")]
		[DefaultValue("")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.oOo_oO.0.;
			}
			set
			{
				this.oOo_oO.0. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O000.o..Text = value;
					return;
				}
				this.O000.o..Text = this.Name;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x0006E844 File Offset: 0x0006CA44
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x0006E852 File Offset: 0x0006CA52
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

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0006E854 File Offset: 0x0006CA54
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x0006E866 File Offset: 0x0006CA66
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O000.o.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O000.o.
				});
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0006E882 File Offset: 0x0006CA82
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x0006E88F File Offset: 0x0006CA8F
		[MergableProperty(true)]
		[Category("外观")]
		[DefaultValue(2)]
		[DisplayName("边框样式")]
		[o_oo_oOo__(0.4)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O000.o..BorderStyle;
			}
			set
			{
				this.O000.o..BorderStyle = value;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0006E89D File Offset: 0x0006CA9D
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x0006E8AA File Offset: 0x0006CAAA
		[o_oo_oOo__(0.41)]
		[Category("外观")]
		[DefaultValue(-10197916)]
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
		public Color BorderColor
		{
			get
			{
				return this.O000.o..BorderColor;
			}
			set
			{
				this.O000.o..BorderColor = value;
				if (this.O000.o..BorderStyle != BorderStyle.FixedSingle)
				{
					this.O000.o..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0006E8D2 File Offset: 0x0006CAD2
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0006E8DA File Offset: 0x0006CADA
		[O0_O0O(true)]
		[o_00__("0769")]
		[Category("事件")]
		[Description("选择不同字体后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.1)]
		public EventString ValueChanged
		{
			get
			{
				return this.OOOO.OO0__Oo.;
			}
			set
			{
				this.OOOO.OO0__Oo. = value;
			}
		}

		// Token: 0x040006E4 RID: 1764
		private C1FontPicker <<EMPTY_NAME>>;

		// Token: 0x040006E5 RID: 1765
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E6 RID: 1766
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040006E7 RID: 1767
		private string <<EMPTY_NAME>>;

		// Token: 0x040006E8 RID: 1768
		private EventString <<EMPTY_NAME>>;
	}
}
