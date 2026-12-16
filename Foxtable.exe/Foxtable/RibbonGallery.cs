using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048E RID: 1166
	[O000o00("RibbonGallery")]
	internal class RibbonGallery : RibbonDropDownItem
	{
		// Token: 0x06004F4A RID: 20298 RVA: 0x00238D9F File Offset: 0x00236F9F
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

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06004F4B RID: 20299 RVA: 0x00238DDC File Offset: 0x00236FDC
		// (set) Token: 0x06004F4C RID: 20300 RVA: 0x00238DF7 File Offset: 0x00236FF7
		[DisplayName("标题")]
		[Category("属性")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06004F4D RID: 20301 RVA: 0x00238E00 File Offset: 0x00237000
		// (set) Token: 0x06004F4E RID: 20302 RVA: 0x00238E08 File Offset: 0x00237008
		[DefaultValue(true)]
		[Category("属性")]
		[o_oo_oOo__(1.2)]
		[DisplayName("命令模式")]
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

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06004F4F RID: 20303 RVA: 0x00238E11 File Offset: 0x00237011
		// (set) Token: 0x06004F50 RID: 20304 RVA: 0x00238E19 File Offset: 0x00237019
		[DefaultValue(true)]
		[DisplayName("默认展开")]
		[Category("属性")]
		[o_oo_oOo__(1.21)]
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

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06004F51 RID: 20305 RVA: 0x00238E22 File Offset: 0x00237022
		// (set) Token: 0x06004F52 RID: 20306 RVA: 0x00238E2A File Offset: 0x0023702A
		[o_oo_oOo__(1.3)]
		[DefaultValue(true)]
		[Description("项目宽度，单位为像素")]
		[Category("属性")]
		[DisplayName("项目宽度")]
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

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06004F53 RID: 20307 RVA: 0x00238E33 File Offset: 0x00237033
		// (set) Token: 0x06004F54 RID: 20308 RVA: 0x00238E3B File Offset: 0x0023703B
		[o_oo_oOo__(1.31)]
		[Description("项目高度，单位为像素")]
		[Category("属性")]
		[DisplayName("项目高度")]
		[DefaultValue(true)]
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

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06004F55 RID: 20309 RVA: 0x00238E44 File Offset: 0x00237044
		// (set) Token: 0x06004F56 RID: 20310 RVA: 0x00238E4C File Offset: 0x0023704C
		[Description("标题是否位于图标的下面")]
		[o_oo_oOo__(1.32)]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("项目标题居下")]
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

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06004F57 RID: 20311 RVA: 0x00238E55 File Offset: 0x00237055
		// (set) Token: 0x06004F58 RID: 20312 RVA: 0x00238E5D File Offset: 0x0023705D
		[Category("属性")]
		[DisplayName("可见项目数")]
		[DefaultValue(true)]
		[Description("横向可见项目数")]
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

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06004F59 RID: 20313 RVA: 0x00238E6D File Offset: 0x0023706D
		// (set) Token: 0x06004F5A RID: 20314 RVA: 0x00238E74 File Offset: 0x00237074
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

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06004F5B RID: 20315 RVA: 0x00238E76 File Offset: 0x00237076
		// (set) Token: 0x06004F5C RID: 20316 RVA: 0x00238E7E File Offset: 0x0023707E
		[o_00__("3083")]
		[Description("非命令模式查下，选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06004F5D RID: 20317 RVA: 0x00238E87 File Offset: 0x00237087
		// (set) Token: 0x06004F5E RID: 20318 RVA: 0x00238E8F File Offset: 0x0023708F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3082")]
		[Category("事件")]
		[Description("命令模式查下，单击不同项目后执行。")]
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

		// Token: 0x04002069 RID: 8297
		private string <<EMPTY_NAME>>;

		// Token: 0x0400206A RID: 8298
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400206B RID: 8299
		private int <<EMPTY_NAME>>;

		// Token: 0x0400206C RID: 8300
		private int <<EMPTY_NAME>>;

		// Token: 0x0400206D RID: 8301
		private int <<EMPTY_NAME>>;

		// Token: 0x0400206E RID: 8302
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400206F RID: 8303
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002070 RID: 8304
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002071 RID: 8305
		private bool <<EMPTY_NAME>>;
	}
}
