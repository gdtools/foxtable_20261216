using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047B RID: 1147
	[O000o00("RibbonDatePicker")]
	[o_00__("2035")]
	internal class RibbonDatePicker : RibbonItem
	{
		// Token: 0x06004C80 RID: 19584 RVA: 0x00201D25 File Offset: 0x001FFF25
		public RibbonDatePicker(DataRow A_0) : base(A_0)
		{
			this.o0.oo0o. = "日期:";
			this.o0.oo0o. = 75;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06004C81 RID: 19585 RVA: 0x00201D49 File Offset: 0x001FFF49
		// (set) Token: 0x06004C82 RID: 19586 RVA: 0x00201D51 File Offset: 0x001FFF51
		[o_oo_oOo__(1.1)]
		[DefaultValue("日期:")]
		[Category("属性")]
		[DisplayName("标题")]
		public string Label
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06004C83 RID: 19587 RVA: 0x00201D5A File Offset: 0x001FFF5A
		// (set) Token: 0x06004C84 RID: 19588 RVA: 0x00201D62 File Offset: 0x001FFF62
		[DisplayName("宽度")]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		public int TextAreaWidth
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06004C85 RID: 19589 RVA: 0x00201D6B File Offset: 0x001FFF6B
		// (set) Token: 0x06004C86 RID: 19590 RVA: 0x00201D73 File Offset: 0x001FFF73
		[o_oo_oOo__(0.1)]
		[Description("取消修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ChangeCanceled
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06004C87 RID: 19591 RVA: 0x00201D7C File Offset: 0x001FFF7C
		// (set) Token: 0x06004C88 RID: 19592 RVA: 0x00201D84 File Offset: 0x001FFF84
		[o_oo_oOo__(0.2)]
		[Category("事件")]
		[Description("提交修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ChangeCommitted
		{
			get
			{
				return this.O_o0_ooO.0.;
			}
			set
			{
				this.O_o0_ooO.0. = value;
			}
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06004C89 RID: 19593 RVA: 0x00201D8D File Offset: 0x001FFF8D
		// (set) Token: 0x06004C8A RID: 19594 RVA: 0x00201D95 File Offset: 0x001FFF95
		[Description("值改变后执行。")]
		[o_oo_oOo__(0.3)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.OO_O.0.;
			}
			set
			{
				this.OO_O.0. = value;
			}
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06004C8B RID: 19595 RVA: 0x00201D9E File Offset: 0x001FFF9E
		// (set) Token: 0x06004C8C RID: 19596 RVA: 0x00201DA6 File Offset: 0x001FFFA6
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("获得输入焦点后执行。")]
		[O0_O0O(true)]
		public EventString GotFocus
		{
			get
			{
				return this.ooO.0___.;
			}
			set
			{
				this.ooO.0___. = value;
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06004C8D RID: 19597 RVA: 0x00201DAF File Offset: 0x001FFFAF
		// (set) Token: 0x06004C8E RID: 19598 RVA: 0x00201DB7 File Offset: 0x001FFFB7
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.5)]
		[Category("事件")]
		[Description("失去输入焦点后执行。")]
		[O0_O0O(true)]
		public EventString LostFocus
		{
			get
			{
				return this.O__0_00._0.;
			}
			set
			{
				this.O__0_00._0. = value;
			}
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06004C8F RID: 19599 RVA: 0x00201DC0 File Offset: 0x001FFFC0
		// (set) Token: 0x06004C90 RID: 19600 RVA: 0x00201DC3 File Offset: 0x001FFFC3
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04001F72 RID: 8050
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F73 RID: 8051
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F74 RID: 8052
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F75 RID: 8053
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F76 RID: 8054
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F77 RID: 8055
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F78 RID: 8056
		private EventString <<EMPTY_NAME>>;
	}
}
