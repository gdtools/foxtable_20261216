using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000421 RID: 1057
	internal class ProgressBarProperty : ControlPropertyBase
	{
		// Token: 0x06004749 RID: 18249 RVA: 0x001F3BCF File Offset: 0x001F1DCF
		public ProgressBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0o0.o. = (ProgressBar)A_0.ChildControl;
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x0600474A RID: 18250 RVA: 0x001F3BE9 File Offset: 0x001F1DE9
		// (set) Token: 0x0600474B RID: 18251 RVA: 0x001F3BF1 File Offset: 0x001F1DF1
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.O0o0.o.;
			}
			set
			{
				this.O0o0.o. = value;
			}
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x001F3BFA File Offset: 0x001F1DFA
		// (set) Token: 0x0600474D RID: 18253 RVA: 0x001F3C07 File Offset: 0x001F1E07
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[Category("进度")]
		[DefaultValue(50)]
		[DisplayName("当前值")]
		public int Value
		{
			get
			{
				return this.O0o0.o..Value;
			}
			set
			{
				this.O0o0.o..Value = value;
			}
		}

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x0600474E RID: 18254 RVA: 0x001F3C15 File Offset: 0x001F1E15
		// (set) Token: 0x0600474F RID: 18255 RVA: 0x001F3C22 File Offset: 0x001F1E22
		[o_oo_oOo__(2.0)]
		[Category("进度")]
		[MergableProperty(true)]
		[DefaultValue(100)]
		[DisplayName("最大值")]
		public int Maximum
		{
			get
			{
				return this.O0o0.o..Maximum;
			}
			set
			{
				this.O0o0.o..Maximum = value;
			}
		}

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06004750 RID: 18256 RVA: 0x001F3C30 File Offset: 0x001F1E30
		// (set) Token: 0x06004751 RID: 18257 RVA: 0x001F3C3D File Offset: 0x001F1E3D
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DisplayName("最小值")]
		[Category("进度")]
		public int Minimum
		{
			get
			{
				return this.O0o0.o..Minimum;
			}
			set
			{
				this.O0o0.o..Minimum = value;
			}
		}

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06004752 RID: 18258 RVA: 0x001F3C4B File Offset: 0x001F1E4B
		// (set) Token: 0x06004753 RID: 18259 RVA: 0x001F3C58 File Offset: 0x001F1E58
		[DisplayName("样式")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[Category("进度")]
		[DefaultValue(0)]
		public ProgressBarStyle Style
		{
			get
			{
				return this.O0o0.o..Style;
			}
			set
			{
				this.O0o0.o..Style = value;
			}
		}

		// Token: 0x04001CC9 RID: 7369
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04001CCA RID: 7370
		private string <<EMPTY_NAME>>;
	}
}
