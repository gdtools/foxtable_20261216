using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using C1.Win.C1Ribbon;

namespace Foxtable
{
	// Token: 0x02000481 RID: 1153
	internal class RibbonTopTab : RibbonBase
	{
		// Token: 0x06004CF4 RID: 19700 RVA: 0x00202215 File Offset: 0x00200415
		internal RibbonTopTab(DataRow A_0) : base(A_0)
		{
			this.o0oo0.0Oo__0_. = ContextualTabColor.Orange;
			this.o0oo0.0Oo__0_. = System.Drawing.Color.Transparent;
			this.OO_O_0o0.O0_0_. = true;
			this.oo._OO0oo_. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06004CF5 RID: 19701 RVA: 0x00202246 File Offset: 0x00200446
		// (set) Token: 0x06004CF6 RID: 19702 RVA: 0x00202261 File Offset: 0x00200461
		[Category("属性")]
		[o_oo_oOo__(2.0)]
		[DisplayName("标题")]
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

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06004CF7 RID: 19703 RVA: 0x0020226A File Offset: 0x0020046A
		// (set) Token: 0x06004CF8 RID: 19704 RVA: 0x00202272 File Offset: 0x00200472
		[DisplayName("提示")]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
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

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06004CF9 RID: 19705 RVA: 0x0020227B File Offset: 0x0020047B
		// (set) Token: 0x06004CFA RID: 19706 RVA: 0x00202283 File Offset: 0x00200483
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(16777215)]
		[DisplayName("背景颜色")]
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

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06004CFB RID: 19707 RVA: 0x0020228C File Offset: 0x0020048C
		// (set) Token: 0x06004CFC RID: 19708 RVA: 0x00202294 File Offset: 0x00200494
		[Category("属性")]
		[o_oo_oOo__(5.0)]
		[DisplayName("字体颜色")]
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

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06004CFD RID: 19709 RVA: 0x0020229D File Offset: 0x0020049D
		// (set) Token: 0x06004CFE RID: 19710 RVA: 0x002022A5 File Offset: 0x002004A5
		[DefaultValue(true)]
		[o_oo_oOo__(6.0)]
		[Category("属性")]
		[DisplayName("可见")]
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

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06004CFF RID: 19711 RVA: 0x002022AE File Offset: 0x002004AE
		// (set) Token: 0x06004D00 RID: 19712 RVA: 0x002022B6 File Offset: 0x002004B6
		[o_oo_oOo__(7.0)]
		[Category("属性")]
		[DisplayName("可选")]
		[DefaultValue(true)]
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

		// Token: 0x04001FA2 RID: 8098
		private ContextualTabColor <<EMPTY_NAME>>;

		// Token: 0x04001FA3 RID: 8099
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001FA4 RID: 8100
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FA5 RID: 8101
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FA6 RID: 8102
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FA7 RID: 8103
		private bool <<EMPTY_NAME>>;
	}
}
