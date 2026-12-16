using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200018C RID: 396
	internal class FontPickerProperty : ControlPropertyBase
	{
		// Token: 0x06001303 RID: 4867 RVA: 0x00083C0C File Offset: 0x00081E0C
		internal FontPickerProperty(ControlHolder A_0) : base(A_0)
		{
			this.O000.o. = (C1FontPicker)A_0.ChildControl;
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x00083C26 File Offset: 0x00081E26
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x00083C2E File Offset: 0x00081E2E
		[Category("基本")]
		[o_oo_oOo__(2.3)]
		[Description("是否禁止用户修改。")]
		[DisplayName("只读")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x00083C37 File Offset: 0x00081E37
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x00083C3F File Offset: 0x00081E3F
		[Category("基本")]
		[o_oo_oOo__(2.1)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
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

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x00083C78 File Offset: 0x00081E78
		// (set) Token: 0x06001309 RID: 4873 RVA: 0x00083C86 File Offset: 0x00081E86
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

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x00083C88 File Offset: 0x00081E88
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x00083C9A File Offset: 0x00081E9A
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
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

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x00083CB6 File Offset: 0x00081EB6
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x00083CC3 File Offset: 0x00081EC3
		[DisplayName("边框样式")]
		[Category("外观")]
		[o_oo_oOo__(0.4)]
		[MergableProperty(true)]
		[DefaultValue(2)]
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

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x00083CD1 File Offset: 0x00081ED1
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x00083CDE File Offset: 0x00081EDE
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(-10197916)]
		[o_oo_oOo__(0.41)]
		[DisplayName("边框颜色")]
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x00083D06 File Offset: 0x00081F06
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x00083D0E File Offset: 0x00081F0E
		[o_oo_oOo__(0.1)]
		[Description("选择不同字体后执行")]
		[O0_O0O(true)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0769")]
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

		// Token: 0x04000758 RID: 1880
		private C1FontPicker <<EMPTY_NAME>>;

		// Token: 0x04000759 RID: 1881
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400075A RID: 1882
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x0400075B RID: 1883
		private string <<EMPTY_NAME>>;

		// Token: 0x0400075C RID: 1884
		private EventString <<EMPTY_NAME>>;
	}
}
