using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047D RID: 1149
	internal class RibbonGalleryItem : RibbonBase
	{
		// Token: 0x06004CA6 RID: 19622 RVA: 0x00201EBE File Offset: 0x002000BE
		public RibbonGalleryItem(DataRow A_0) : base(A_0)
		{
			this.Oo.00_OoO__o. = true;
			this.OO00o0__0._. = true;
			this.o_0_00.O. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06004CA7 RID: 19623 RVA: 0x00201EE4 File Offset: 0x002000E4
		// (set) Token: 0x06004CA8 RID: 19624 RVA: 0x00201EEC File Offset: 0x002000EC
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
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

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06004CA9 RID: 19625 RVA: 0x00201EF5 File Offset: 0x002000F5
		// (set) Token: 0x06004CAA RID: 19626 RVA: 0x00201EFD File Offset: 0x002000FD
		[o_oo_oOo__(2.0)]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
		[Category("属性")]
		[DisplayName("图标")]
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

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06004CAB RID: 19627 RVA: 0x00201F06 File Offset: 0x00200106
		// (set) Token: 0x06004CAC RID: 19628 RVA: 0x00201F0E File Offset: 0x0020010E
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

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06004CAD RID: 19629 RVA: 0x00201F17 File Offset: 0x00200117
		// (set) Token: 0x06004CAE RID: 19630 RVA: 0x00201F1F File Offset: 0x0020011F
		[DefaultValue(true)]
		[DisplayName("可用")]
		[o_oo_oOo__(6.0)]
		[Category("属性")]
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

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06004CAF RID: 19631 RVA: 0x00201F28 File Offset: 0x00200128
		// (set) Token: 0x06004CB0 RID: 19632 RVA: 0x00201F30 File Offset: 0x00200130
		[o_oo_oOo__(7.0)]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("可见")]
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

		// Token: 0x04001F82 RID: 8066
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F83 RID: 8067
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F84 RID: 8068
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F85 RID: 8069
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F86 RID: 8070
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F87 RID: 8071
		private bool <<EMPTY_NAME>>;
	}
}
