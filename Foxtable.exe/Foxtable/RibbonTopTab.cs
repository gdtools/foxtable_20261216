using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using C1.Win.C1Ribbon;

namespace Foxtable
{
	// Token: 0x02000493 RID: 1171
	internal class RibbonTopTab : RibbonBase
	{
		// Token: 0x06004FAD RID: 20397 RVA: 0x002391ED File Offset: 0x002373ED
		internal RibbonTopTab(DataRow A_0) : base(A_0)
		{
			this.o0oo0.0Oo__0_. = ContextualTabColor.Orange;
			this.o0oo0.0Oo__0_. = System.Drawing.Color.Transparent;
			this.OO_O_0o0.O0_0_. = true;
			this.oo._OO0oo_. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06004FAE RID: 20398 RVA: 0x0023921E File Offset: 0x0023741E
		// (set) Token: 0x06004FAF RID: 20399 RVA: 0x00239239 File Offset: 0x00237439
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.o0oo0.0Oo__0_. == null)
				{
					this.o0oo0.0Oo__0_. = "";
				}
				return this.o0oo0.0Oo__0_.;
			}
			set
			{
				this.o0oo0.0Oo__0_. = value;
			}
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06004FB0 RID: 20400 RVA: 0x00239242 File Offset: 0x00237442
		// (set) Token: 0x06004FB1 RID: 20401 RVA: 0x0023924A File Offset: 0x0023744A
		[DisplayName("提示")]
		[Category("属性")]
		[o_oo_oOo__(3.0)]
		public string ToolTip
		{
			get
			{
				return this.oo._OO0oo_.;
			}
			set
			{
				this.oo._OO0oo_. = value;
			}
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06004FB2 RID: 20402 RVA: 0x00239253 File Offset: 0x00237453
		// (set) Token: 0x06004FB3 RID: 20403 RVA: 0x0023925B File Offset: 0x0023745B
		[DisplayName("背景颜色")]
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(16777215)]
		public ContextualTabColor Color
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
			set
			{
				this.o0oo0.0Oo__0_. = value;
			}
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06004FB4 RID: 20404 RVA: 0x00239264 File Offset: 0x00237464
		// (set) Token: 0x06004FB5 RID: 20405 RVA: 0x0023926C File Offset: 0x0023746C
		[DisplayName("字体颜色")]
		[Category("属性")]
		[o_oo_oOo__(5.0)]
		public Color ForeColor
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
			set
			{
				this.o0oo0.0Oo__0_. = value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06004FB6 RID: 20406 RVA: 0x00239275 File Offset: 0x00237475
		// (set) Token: 0x06004FB7 RID: 20407 RVA: 0x0023927D File Offset: 0x0023747D
		[DefaultValue(true)]
		[DisplayName("可见")]
		[o_oo_oOo__(6.0)]
		[Category("属性")]
		public bool Visible
		{
			get
			{
				return this.OO_O_0o0.O0_0_.;
			}
			set
			{
				this.OO_O_0o0.O0_0_. = value;
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06004FB8 RID: 20408 RVA: 0x00239286 File Offset: 0x00237486
		// (set) Token: 0x06004FB9 RID: 20409 RVA: 0x0023928E File Offset: 0x0023748E
		[DefaultValue(true)]
		[o_oo_oOo__(7.0)]
		[DisplayName("可选")]
		[Category("属性")]
		public bool Clickable
		{
			get
			{
				return this.oo._OO0oo_.;
			}
			set
			{
				this.oo._OO0oo_. = value;
			}
		}

		// Token: 0x04002092 RID: 8338
		private ContextualTabColor <<EMPTY_NAME>>;

		// Token: 0x04002093 RID: 8339
		private Color <<EMPTY_NAME>>;

		// Token: 0x04002094 RID: 8340
		private string <<EMPTY_NAME>>;

		// Token: 0x04002095 RID: 8341
		private string <<EMPTY_NAME>>;

		// Token: 0x04002096 RID: 8342
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002097 RID: 8343
		private bool <<EMPTY_NAME>>;
	}
}
