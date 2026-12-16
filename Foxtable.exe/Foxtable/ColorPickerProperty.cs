using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000189 RID: 393
	internal class ColorPickerProperty : ControlPropertyBase
	{
		// Token: 0x060012C5 RID: 4805 RVA: 0x0008390C File Offset: 0x00081B0C
		internal ColorPickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_.__ooOO0. = (C1ColorPicker)A_0.ChildControl;
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x00083926 File Offset: 0x00081B26
		// (set) Token: 0x060012C7 RID: 4807 RVA: 0x00083933 File Offset: 0x00081B33
		[MergableProperty(false)]
		[Category("基本")]
		[o_oo_oOo__(2.2)]
		[DisplayName("默认颜色")]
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

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x00083941 File Offset: 0x00081B41
		// (set) Token: 0x060012C9 RID: 4809 RVA: 0x00083949 File Offset: 0x00081B49
		[DefaultValue(0)]
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[MergableProperty(true)]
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

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x00083952 File Offset: 0x00081B52
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x0008395A File Offset: 0x00081B5A
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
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

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x00083990 File Offset: 0x00081B90
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x0008399E File Offset: 0x00081B9E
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

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000839A0 File Offset: 0x00081BA0
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x000839B2 File Offset: 0x00081BB2
		[TypeConverter(typeof(oO_O_o))]
		[DefaultValue("(default)")]
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x000839CE File Offset: 0x00081BCE
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x000839DB File Offset: 0x00081BDB
		[DefaultValue(2)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("边框样式")]
		[o_oo_oOo__(0.4)]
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000839E9 File Offset: 0x00081BE9
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x000839F6 File Offset: 0x00081BF6
		[o_oo_oOo__(0.41)]
		[MergableProperty(true)]
		[Category("外观")]
		[DisplayName("边框颜色")]
		[DefaultValue(-10197916)]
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x00083A1E File Offset: 0x00081C1E
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x00083A26 File Offset: 0x00081C26
		[Category("事件")]
		[o_oo_oOo__(0.1)]
		[Description("选择不同颜色后执行")]
		[O0_O0O(true)]
		[o_00__("")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x0400073F RID: 1855
		private C1ColorPicker <<EMPTY_NAME>>;

		// Token: 0x04000740 RID: 1856
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000741 RID: 1857
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000742 RID: 1858
		private string <<EMPTY_NAME>>;
	}
}
