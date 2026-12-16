using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000470 RID: 1136
	internal class RibbonItemContainer : RibbonBase
	{
		// Token: 0x06004C1A RID: 19482 RVA: 0x002018E5 File Offset: 0x001FFAE5
		public RibbonItemContainer(DataRow A_0) : base(A_0)
		{
			this.o.0o0O0. = true;
			this.o__oO._O. = true;
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06004C1B RID: 19483 RVA: 0x002018FC File Offset: 0x001FFAFC
		// (set) Token: 0x06004C1C RID: 19484 RVA: 0x00201904 File Offset: 0x001FFB04
		[DisplayName("提示")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		public string ToolTip
		{
			get
			{
				return this.o_._0o0O__0000.;
			}
			set
			{
				this.o_._0o0O__0000. = value;
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x0020190D File Offset: 0x001FFB0D
		// (set) Token: 0x06004C1E RID: 19486 RVA: 0x00201915 File Offset: 0x001FFB15
		[Category("属性")]
		[DisplayName("可用")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06004C1F RID: 19487 RVA: 0x0020191E File Offset: 0x001FFB1E
		// (set) Token: 0x06004C20 RID: 19488 RVA: 0x00201926 File Offset: 0x001FFB26
		[DefaultValue(true)]
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DisplayName("可见")]
		public bool Visible
		{
			get
			{
				return this.o__oO._O.;
			}
			set
			{
				this.o__oO._O. = value;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06004C21 RID: 19489 RVA: 0x0020192F File Offset: 0x001FFB2F
		// (set) Token: 0x06004C22 RID: 19490 RVA: 0x00201936 File Offset: 0x001FFB36
		[o_oo_oOo__(5.0)]
		[DisplayName("项目")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		public Hashtable Items
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06004C23 RID: 19491 RVA: 0x00201938 File Offset: 0x001FFB38
		// (set) Token: 0x06004C24 RID: 19492 RVA: 0x00201940 File Offset: 0x001FFB40
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[Category("事件")]
		[Description("鼠标进入的时候执行。")]
		[O0_O0O(true)]
		public EventString MouseEnter
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06004C25 RID: 19493 RVA: 0x00201949 File Offset: 0x001FFB49
		// (set) Token: 0x06004C26 RID: 19494 RVA: 0x00201951 File Offset: 0x001FFB51
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(2.0)]
		[Category("事件")]
		[Description("鼠标离开的时候执行。")]
		[O0_O0O(true)]
		public EventString MouseLeave
		{
			get
			{
				return this.o__oO._O.;
			}
			set
			{
				this.o__oO._O. = value;
			}
		}

		// Token: 0x04001F4A RID: 8010
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F4B RID: 8011
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F4C RID: 8012
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F4D RID: 8013
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F4E RID: 8014
		private EventString <<EMPTY_NAME>>;
	}
}
