using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048F RID: 1167
	internal class RibbonGalleryItem : RibbonBase
	{
		// Token: 0x06004F5F RID: 20319 RVA: 0x00238E98 File Offset: 0x00237098
		public RibbonGalleryItem(DataRow A_0) : base(A_0)
		{
			this.Oo.00_OoO__o. = true;
			this.OO00o0__0._. = true;
			this.o_0_00.O. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06004F60 RID: 20320 RVA: 0x00238EBE File Offset: 0x002370BE
		// (set) Token: 0x06004F61 RID: 20321 RVA: 0x00238EC6 File Offset: 0x002370C6
		[DisplayName("标题")]
		[Category("属性")]
		[o_oo_oOo__(1.1)]
		public string Text
		{
			get
			{
				return this.oo0.OOO0o0_.;
			}
			set
			{
				this.oo0.OOO0o0_. = value;
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06004F62 RID: 20322 RVA: 0x00238ECF File Offset: 0x002370CF
		// (set) Token: 0x06004F63 RID: 20323 RVA: 0x00238ED7 File Offset: 0x002370D7
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[DisplayName("图标")]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		public string Image
		{
			get
			{
				return this.OO00o0__0._.;
			}
			set
			{
				this.OO00o0__0._. = value;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06004F64 RID: 20324 RVA: 0x00238EE0 File Offset: 0x002370E0
		// (set) Token: 0x06004F65 RID: 20325 RVA: 0x00238EE8 File Offset: 0x002370E8
		[DisplayName("提示")]
		[o_oo_oOo__(5.0)]
		[Category("属性")]
		public string ToolTip
		{
			get
			{
				return this.o_0_00.O.;
			}
			set
			{
				this.o_0_00.O. = value;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06004F66 RID: 20326 RVA: 0x00238EF1 File Offset: 0x002370F1
		// (set) Token: 0x06004F67 RID: 20327 RVA: 0x00238EF9 File Offset: 0x002370F9
		[o_oo_oOo__(6.0)]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("可用")]
		public bool Enabled
		{
			get
			{
				return this.Oo.00_OoO__o.;
			}
			set
			{
				this.Oo.00_OoO__o. = value;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06004F68 RID: 20328 RVA: 0x00238F02 File Offset: 0x00237102
		// (set) Token: 0x06004F69 RID: 20329 RVA: 0x00238F0A File Offset: 0x0023710A
		[o_oo_oOo__(7.0)]
		[Category("属性")]
		[DisplayName("可见")]
		[DefaultValue(true)]
		public bool Visible
		{
			get
			{
				return this.OO00o0__0._.;
			}
			set
			{
				this.OO00o0__0._. = value;
			}
		}

		// Token: 0x04002072 RID: 8306
		private string <<EMPTY_NAME>>;

		// Token: 0x04002073 RID: 8307
		private string <<EMPTY_NAME>>;

		// Token: 0x04002074 RID: 8308
		private string <<EMPTY_NAME>>;

		// Token: 0x04002075 RID: 8309
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002076 RID: 8310
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002077 RID: 8311
		private bool <<EMPTY_NAME>>;
	}
}
