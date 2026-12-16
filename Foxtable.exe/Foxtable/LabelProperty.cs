using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000417 RID: 1047
	internal class LabelProperty : ControlPropertyBase
	{
		// Token: 0x0600464A RID: 17994 RVA: 0x001F2B21 File Offset: 0x001F0D21
		public LabelProperty(ControlHolder A_0) : base(A_0)
		{
			this.o.OOoOO. = (C1Label)A_0.ChildControl;
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x001F2B3B File Offset: 0x001F0D3B
		// (set) Token: 0x0600464C RID: 17996 RVA: 0x001F2B48 File Offset: 0x001F0D48
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DisplayName("文本")]
		[Category("基本")]
		[Editor(typeof(Oo__o0_), typeof(UITypeEditor))]
		public virtual string Text
		{
			get
			{
				return this.o.OOoOO..Text;
			}
			set
			{
				this.o.OOoOO..Value = value;
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x0600464D RID: 17997 RVA: 0x001F2B56 File Offset: 0x001F0D56
		// (set) Token: 0x0600464E RID: 17998 RVA: 0x001F2B5E File Offset: 0x001F0D5E
		[DisplayName("格式符号")]
		[o_oo_oOo__(10.0)]
		[Category("基本")]
		[MergableProperty(true)]
		public string FormatString
		{
			get
			{
				return this.oo0.ooOo_OO0O.;
			}
			set
			{
				this.oo0.ooOo_OO0O. = value;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x0600464F RID: 17999 RVA: 0x001F2B67 File Offset: 0x001F0D67
		// (set) Token: 0x06004650 RID: 18000 RVA: 0x001F2B6F File Offset: 0x001F0D6F
		[DefaultValue("")]
		[DisplayName("绑定到")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[Category("基本")]
		public string BindingField
		{
			get
			{
				return this.o.OOoOO.;
			}
			set
			{
				this.o.OOoOO. = value;
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06004651 RID: 18001 RVA: 0x001F2B78 File Offset: 0x001F0D78
		// (set) Token: 0x06004652 RID: 18002 RVA: 0x001F2B8A File Offset: 0x001F0D8A
		[DefaultValue("(none)")]
		[Category("外观")]
		[DisplayName("样式")]
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o.OOoOO.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o.OOoOO.
				});
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06004653 RID: 18003 RVA: 0x001F2BA6 File Offset: 0x001F0DA6
		// (set) Token: 0x06004654 RID: 18004 RVA: 0x001F2BB3 File Offset: 0x001F0DB3
		[MergableProperty(true)]
		[o_oo_oOo__(5.1)]
		[DisplayName("自动大小")]
		[Category("位置")]
		[DefaultValue(true)]
		public bool AutoSize
		{
			get
			{
				return this.o.OOoOO..AutoSize;
			}
			set
			{
				this.o.OOoOO..AutoSize = value;
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06004655 RID: 18005 RVA: 0x001F2BC1 File Offset: 0x001F0DC1
		// (set) Token: 0x06004656 RID: 18006 RVA: 0x001F2BCE File Offset: 0x001F0DCE
		[DisplayName("边框样式")]
		[o_oo_oOo__(3.1)]
		[Category("外观")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o.OOoOO..BorderStyle;
			}
			set
			{
				this.o.OOoOO..BorderStyle = value;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06004657 RID: 18007 RVA: 0x001F2BDC File Offset: 0x001F0DDC
		// (set) Token: 0x06004658 RID: 18008 RVA: 0x001F2BE9 File Offset: 0x001F0DE9
		[o_oo_oOo__(3.11)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("边框颜色")]
		[DefaultValue(-10197916)]
		public Color BorderColor
		{
			get
			{
				return this.o.OOoOO..BorderColor;
			}
			set
			{
				this.o.OOoOO..BorderColor = value;
				if (this.o.OOoOO..BorderStyle != BorderStyle.FixedSingle)
				{
					this.o.OOoOO..BorderStyle = BorderStyle.FixedSingle;
				}
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06004659 RID: 18009 RVA: 0x001F2C11 File Offset: 0x001F0E11
		// (set) Token: 0x0600465A RID: 18010 RVA: 0x001F2C1E File Offset: 0x001F0E1E
		[Category("外观")]
		[DisplayName("文本位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[DefaultValue(1)]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.o.OOoOO..TextAlign;
			}
			set
			{
				this.o.OOoOO..TextAlign = value;
			}
		}

		// Token: 0x04001C7F RID: 7295
		private C1Label <<EMPTY_NAME>>;

		// Token: 0x04001C80 RID: 7296
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C81 RID: 7297
		private string <<EMPTY_NAME>>;
	}
}
