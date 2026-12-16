using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000411 RID: 1041
	internal class ProgressBarProperty : ControlPropertyBase
	{
		// Token: 0x0600449A RID: 17562 RVA: 0x001C3EE3 File Offset: 0x001C20E3
		public ProgressBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0o0.o. = (ProgressBar)A_0.ChildControl;
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x0600449B RID: 17563 RVA: 0x001C3EFD File Offset: 0x001C20FD
		// (set) Token: 0x0600449C RID: 17564 RVA: 0x001C3F05 File Offset: 0x001C2105
		[MergableProperty(true)]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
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

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x0600449D RID: 17565 RVA: 0x001C3F0E File Offset: 0x001C210E
		// (set) Token: 0x0600449E RID: 17566 RVA: 0x001C3F1B File Offset: 0x001C211B
		[Category("进度")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(50)]
		[MergableProperty(true)]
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

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x0600449F RID: 17567 RVA: 0x001C3F29 File Offset: 0x001C2129
		// (set) Token: 0x060044A0 RID: 17568 RVA: 0x001C3F36 File Offset: 0x001C2136
		[DisplayName("最大值")]
		[Category("进度")]
		[DefaultValue(100)]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x060044A1 RID: 17569 RVA: 0x001C3F44 File Offset: 0x001C2144
		// (set) Token: 0x060044A2 RID: 17570 RVA: 0x001C3F51 File Offset: 0x001C2151
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x060044A3 RID: 17571 RVA: 0x001C3F5F File Offset: 0x001C215F
		// (set) Token: 0x060044A4 RID: 17572 RVA: 0x001C3F6C File Offset: 0x001C216C
		[Category("进度")]
		[MergableProperty(true)]
		[DisplayName("样式")]
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x04001BF4 RID: 7156
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04001BF5 RID: 7157
		private string <<EMPTY_NAME>>;
	}
}
