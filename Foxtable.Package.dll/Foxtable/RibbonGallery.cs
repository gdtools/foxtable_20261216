using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047C RID: 1148
	[O000o00("RibbonGallery")]
	internal class RibbonGallery : RibbonDropDownItem
	{
		// Token: 0x06004C91 RID: 19601 RVA: 0x00201DC5 File Offset: 0x001FFFC5
		public RibbonGallery(DataRow A_0) : base(A_0)
		{
			this.Oo_0.0oO. = true;
			this.Oo.00_OoO__o. = 72;
			this.Oo0O.oo. = 60;
			this.o_o.Oo00o__00. = 3;
			this.o0oo_o._0. = true;
			this.o_o.Oo00o__00. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06004C92 RID: 19602 RVA: 0x00201E02 File Offset: 0x00200002
		// (set) Token: 0x06004C93 RID: 19603 RVA: 0x00201E1D File Offset: 0x0020001D
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.Oo.00_OoO__o. == null)
				{
					this.Oo.00_OoO__o. = "";
				}
				return this.Oo.00_OoO__o.;
			}
			set
			{
				this.Oo.00_OoO__o. = value;
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06004C94 RID: 19604 RVA: 0x00201E26 File Offset: 0x00200026
		// (set) Token: 0x06004C95 RID: 19605 RVA: 0x00201E2E File Offset: 0x0020002E
		[DisplayName("命令模式")]
		[o_oo_oOo__(1.2)]
		[Category("属性")]
		[DefaultValue(true)]
		public bool CommandMode
		{
			get
			{
				return this.o0oo_o._0.;
			}
			set
			{
				this.o0oo_o._0. = value;
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06004C96 RID: 19606 RVA: 0x00201E37 File Offset: 0x00200037
		// (set) Token: 0x06004C97 RID: 19607 RVA: 0x00201E3F File Offset: 0x0020003F
		[DefaultValue(true)]
		[o_oo_oOo__(1.21)]
		[Category("属性")]
		[DisplayName("默认展开")]
		public bool Expand
		{
			get
			{
				return this.Oo_0.0oO.;
			}
			set
			{
				this.Oo_0.0oO. = value;
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06004C98 RID: 19608 RVA: 0x00201E48 File Offset: 0x00200048
		// (set) Token: 0x06004C99 RID: 19609 RVA: 0x00201E50 File Offset: 0x00200050
		[DisplayName("项目宽度")]
		[Description("项目宽度，单位为像素")]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		[DefaultValue(true)]
		public int ItemWidth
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

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06004C9A RID: 19610 RVA: 0x00201E59 File Offset: 0x00200059
		// (set) Token: 0x06004C9B RID: 19611 RVA: 0x00201E61 File Offset: 0x00200061
		[Category("属性")]
		[DefaultValue(true)]
		[o_oo_oOo__(1.31)]
		[DisplayName("项目高度")]
		[Description("项目高度，单位为像素")]
		public int ItemHeight
		{
			get
			{
				return this.Oo0O.oo.;
			}
			set
			{
				this.Oo0O.oo. = value;
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06004C9C RID: 19612 RVA: 0x00201E6A File Offset: 0x0020006A
		// (set) Token: 0x06004C9D RID: 19613 RVA: 0x00201E72 File Offset: 0x00200072
		[Description("标题是否位于图标的下面")]
		[o_oo_oOo__(1.32)]
		[DefaultValue(true)]
		[DisplayName("项目标题居下")]
		[Category("属性")]
		public bool VerticalLayout
		{
			get
			{
				return this.o_o.Oo00o__00.;
			}
			set
			{
				this.o_o.Oo00o__00. = value;
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06004C9E RID: 19614 RVA: 0x00201E7B File Offset: 0x0020007B
		// (set) Token: 0x06004C9F RID: 19615 RVA: 0x00201E83 File Offset: 0x00200083
		[DisplayName("可见项目数")]
		[DefaultValue(true)]
		[Description("横向可见项目数")]
		[Category("属性")]
		[o_oo_oOo__(1.4)]
		public int VisibleItems
		{
			get
			{
				return this.o_o.Oo00o__00.;
			}
			set
			{
				if (value < 1)
				{
					value = 1;
				}
				this.o_o.Oo00o__00. = value;
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06004CA0 RID: 19616 RVA: 0x00201E93 File Offset: 0x00200093
		// (set) Token: 0x06004CA1 RID: 19617 RVA: 0x00201E9A File Offset: 0x0020009A
		[DisplayName("菜单项目")]
		[o_oo_oOo__(100.0)]
		[Category("属性")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		public Hashtable MenuItems
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06004CA2 RID: 19618 RVA: 0x00201E9C File Offset: 0x0020009C
		// (set) Token: 0x06004CA3 RID: 19619 RVA: 0x00201EA4 File Offset: 0x002000A4
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3083")]
		[Description("非命令模式查下，选择不同项目后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString ItemSelected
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

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06004CA4 RID: 19620 RVA: 0x00201EAD File Offset: 0x002000AD
		// (set) Token: 0x06004CA5 RID: 19621 RVA: 0x00201EB5 File Offset: 0x002000B5
		[Category("事件")]
		[o_00__("3082")]
		[Description("命令模式查下，单击不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
		public EventString ItemClick
		{
			get
			{
				return this.Oo0O.oo.;
			}
			set
			{
				this.Oo0O.oo. = value;
			}
		}

		// Token: 0x04001F79 RID: 8057
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F7A RID: 8058
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7B RID: 8059
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F7C RID: 8060
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F7D RID: 8061
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F7E RID: 8062
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7F RID: 8063
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F80 RID: 8064
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F81 RID: 8065
		private bool <<EMPTY_NAME>>;
	}
}
