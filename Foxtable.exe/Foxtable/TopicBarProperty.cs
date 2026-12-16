using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000426 RID: 1062
	internal class TopicBarProperty : ControlPropertyBase
	{
		// Token: 0x06004872 RID: 18546 RVA: 0x001F4AAA File Offset: 0x001F2CAA
		public TopicBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.o00.oo_. = (Oooo0o___)A_0.ChildControl;
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06004873 RID: 18547 RVA: 0x001F4AC4 File Offset: 0x001F2CC4
		// (set) Token: 0x06004874 RID: 18548 RVA: 0x001F4AD2 File Offset: 0x001F2CD2
		[Browsable(false)]
		[ooOO_0o__oO(false)]
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06004875 RID: 18549 RVA: 0x001F4AD4 File Offset: 0x001F2CD4
		// (set) Token: 0x06004876 RID: 18550 RVA: 0x001F4AE6 File Offset: 0x001F2CE6
		[DefaultValue("(default)")]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DisplayName("样式")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o00.oo_.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o00.oo_.
				});
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06004877 RID: 18551 RVA: 0x001F4B02 File Offset: 0x001F2D02
		// (set) Token: 0x06004878 RID: 18552 RVA: 0x001F4B0A File Offset: 0x001F2D0A
		[Category("事件")]
		[o_00__("0869")]
		[Description("单击命令连接后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
		public EventString TopicLinkClick
		{
			get
			{
				return this.o00.oo_.;
			}
			set
			{
				this.o00.oo_. = value;
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06004879 RID: 18553 RVA: 0x001F4B13 File Offset: 0x001F2D13
		// (set) Token: 0x0600487A RID: 18554 RVA: 0x001F4B1B File Offset: 0x001F2D1B
		[Category("事件")]
		[o_00__("2133")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.0)]
		[Description("展开页面后执行")]
		[O0_O0O(true)]
		public EventString TopicPageExpanded
		{
			get
			{
				return this.o__.0O.;
			}
			set
			{
				this.o__.0O. = value;
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x0600487B RID: 18555 RVA: 0x001F4B24 File Offset: 0x001F2D24
		// (set) Token: 0x0600487C RID: 18556 RVA: 0x001F4B2C File Offset: 0x001F2D2C
		[Description("收缩页面后执行")]
		[o_oo_oOo__(0.0)]
		[o_00__("2134")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString TopicPageCollapsed
		{
			get
			{
				return this.O00_0.O__O.;
			}
			set
			{
				this.O00_0.O__O. = value;
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x0600487D RID: 18557 RVA: 0x001F4B35 File Offset: 0x001F2D35
		// (set) Token: 0x0600487E RID: 18558 RVA: 0x001F4B3D File Offset: 0x001F2D3D
		[Browsable(false)]
		public string Setting
		{
			get
			{
				return this.o00.oo_.;
			}
			set
			{
				this.o00.oo_. = value;
				O_0_OoOoO.o0O0Oo_O.oOO0.(this.o00.oo_., value);
			}
		}

		// Token: 0x04001D37 RID: 7479
		internal Oooo0o___ <<EMPTY_NAME>>;

		// Token: 0x04001D38 RID: 7480
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D39 RID: 7481
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D3A RID: 7482
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D3B RID: 7483
		private string <<EMPTY_NAME>>;
	}
}
