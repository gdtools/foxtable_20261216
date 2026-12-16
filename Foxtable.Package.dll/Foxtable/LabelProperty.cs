using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000407 RID: 1031
	internal class LabelProperty : ControlPropertyBase
	{
		// Token: 0x0600439B RID: 17307 RVA: 0x001C2E35 File Offset: 0x001C1035
		public LabelProperty(ControlHolder A_0) : base(A_0)
		{
			this.o.OOoOO. = (C1Label)A_0.ChildControl;
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x001C2E4F File Offset: 0x001C104F
		// (set) Token: 0x0600439D RID: 17309 RVA: 0x001C2E5C File Offset: 0x001C105C
		[DisplayName("文本")]
		[Category("基本")]
		[MergableProperty(true)]
		[Editor(typeof(Oo__o0_), typeof(UITypeEditor))]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x0600439E RID: 17310 RVA: 0x001C2E6A File Offset: 0x001C106A
		// (set) Token: 0x0600439F RID: 17311 RVA: 0x001C2E72 File Offset: 0x001C1072
		[Category("基本")]
		[DisplayName("格式符号")]
		[MergableProperty(true)]
		[o_oo_oOo__(10.0)]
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

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x060043A0 RID: 17312 RVA: 0x001C2E7B File Offset: 0x001C107B
		// (set) Token: 0x060043A1 RID: 17313 RVA: 0x001C2E83 File Offset: 0x001C1083
		[o_oo_oOo__(2.1)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[DisplayName("绑定到")]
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

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x001C2E8C File Offset: 0x001C108C
		// (set) Token: 0x060043A3 RID: 17315 RVA: 0x001C2E9E File Offset: 0x001C109E
		[o_oo_oOo__(0.0)]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		[DefaultValue("(none)")]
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

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x001C2EBA File Offset: 0x001C10BA
		// (set) Token: 0x060043A5 RID: 17317 RVA: 0x001C2EC7 File Offset: 0x001C10C7
		[DisplayName("自动大小")]
		[o_oo_oOo__(5.1)]
		[MergableProperty(true)]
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

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x060043A6 RID: 17318 RVA: 0x001C2ED5 File Offset: 0x001C10D5
		// (set) Token: 0x060043A7 RID: 17319 RVA: 0x001C2EE2 File Offset: 0x001C10E2
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(3.1)]
		[DefaultValue(0)]
		[DisplayName("边框样式")]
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

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x001C2EF0 File Offset: 0x001C10F0
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x001C2EFD File Offset: 0x001C10FD
		[Category("外观")]
		[DefaultValue(-10197916)]
		[o_oo_oOo__(3.11)]
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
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

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x060043AA RID: 17322 RVA: 0x001C2F25 File Offset: 0x001C1125
		// (set) Token: 0x060043AB RID: 17323 RVA: 0x001C2F32 File Offset: 0x001C1132
		[DisplayName("文本位置")]
		[DefaultValue(1)]
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x04001BAA RID: 7082
		private C1Label <<EMPTY_NAME>>;

		// Token: 0x04001BAB RID: 7083
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BAC RID: 7084
		private string <<EMPTY_NAME>>;
	}
}
