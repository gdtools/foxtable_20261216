using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000489 RID: 1161
	[O000o00("RibbonComboBox")]
	[o_00__("1114")]
	internal class RibbonComboBox : RibbonTextBox
	{
		// Token: 0x06004F14 RID: 20244 RVA: 0x00238B6C File Offset: 0x00236D6C
		public RibbonComboBox(DataRow A_0) : base(A_0)
		{
			this.o__0.____. = 12;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06004F15 RID: 20245 RVA: 0x00238B85 File Offset: 0x00236D85
		// (set) Token: 0x06004F16 RID: 20246 RVA: 0x00238B8D File Offset: 0x00236D8D
		[Category("属性")]
		[o_oo_oOo__(6.0)]
		[DisplayName("最大下拉项目数")]
		[DefaultValue(12)]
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

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06004F17 RID: 20247 RVA: 0x00238B96 File Offset: 0x00236D96
		// (set) Token: 0x06004F18 RID: 20248 RVA: 0x00238B9D File Offset: 0x00236D9D
		[o_oo_oOo__(100.0)]
		[DisplayName("列表项目")]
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

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06004F19 RID: 20249 RVA: 0x00238B9F File Offset: 0x00236D9F
		// (set) Token: 0x06004F1A RID: 20250 RVA: 0x00238BA7 File Offset: 0x00236DA7
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("显示下拉列表后执行。")]
		[o_oo_oOo__(10.0)]
		[Category("事件")]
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

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06004F1B RID: 20251 RVA: 0x00238BB0 File Offset: 0x00236DB0
		// (set) Token: 0x06004F1C RID: 20252 RVA: 0x00238BB8 File Offset: 0x00236DB8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("关闭下拉列表后执行。")]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06004F1D RID: 20253 RVA: 0x00238BC1 File Offset: 0x00236DC1
		// (set) Token: 0x06004F1E RID: 20254 RVA: 0x00238BC9 File Offset: 0x00236DC9
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(11.0)]
		[Description("选择不同项目后执行。")]
		[Category("事件")]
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

		// Token: 0x04002054 RID: 8276
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002055 RID: 8277
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002056 RID: 8278
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002057 RID: 8279
		private int <<EMPTY_NAME>>;
	}
}
