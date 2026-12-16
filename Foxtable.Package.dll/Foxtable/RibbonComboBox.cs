using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000477 RID: 1143
	[o_00__("1114")]
	[O000o00("RibbonComboBox")]
	internal class RibbonComboBox : RibbonTextBox
	{
		// Token: 0x06004C5B RID: 19547 RVA: 0x00201B92 File Offset: 0x001FFD92
		public RibbonComboBox(DataRow A_0) : base(A_0)
		{
			this.o__0.____. = 12;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06004C5C RID: 19548 RVA: 0x00201BAB File Offset: 0x001FFDAB
		// (set) Token: 0x06004C5D RID: 19549 RVA: 0x00201BB3 File Offset: 0x001FFDB3
		[o_oo_oOo__(6.0)]
		[DisplayName("最大下拉项目数")]
		[DefaultValue(12)]
		[Category("属性")]
		public int MaxDropDownItems
		{
			get
			{
				return this.o__0.____.;
			}
			set
			{
				this.o__0.____. = value;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06004C5E RID: 19550 RVA: 0x00201BBC File Offset: 0x001FFDBC
		// (set) Token: 0x06004C5F RID: 19551 RVA: 0x00201BC3 File Offset: 0x001FFDC3
		[DisplayName("列表项目")]
		[Category("属性")]
		[o_oo_oOo__(100.0)]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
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

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06004C60 RID: 19552 RVA: 0x00201BC5 File Offset: 0x001FFDC5
		// (set) Token: 0x06004C61 RID: 19553 RVA: 0x00201BCD File Offset: 0x001FFDCD
		[Category("事件")]
		[o_oo_oOo__(10.0)]
		[Description("显示下拉列表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DropDown
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06004C62 RID: 19554 RVA: 0x00201BD6 File Offset: 0x001FFDD6
		// (set) Token: 0x06004C63 RID: 19555 RVA: 0x00201BDE File Offset: 0x001FFDDE
		[Description("关闭下拉列表后执行。")]
		[o_oo_oOo__(11.0)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DropDownClosed
		{
			get
			{
				return this.o_oO__.oO0O.;
			}
			set
			{
				this.o_oO__.oO0O. = value;
			}
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06004C64 RID: 19556 RVA: 0x00201BE7 File Offset: 0x001FFDE7
		// (set) Token: 0x06004C65 RID: 19557 RVA: 0x00201BEF File Offset: 0x001FFDEF
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(11.0)]
		[Category("事件")]
		[Description("选择不同项目后执行。")]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.oO0_.o.;
			}
			set
			{
				this.oO0_.o. = value;
			}
		}

		// Token: 0x04001F64 RID: 8036
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F65 RID: 8037
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F66 RID: 8038
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F67 RID: 8039
		private int <<EMPTY_NAME>>;
	}
}
