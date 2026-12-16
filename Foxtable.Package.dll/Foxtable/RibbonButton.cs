using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Foxtable
{
	// Token: 0x02000471 RID: 1137
	[O000o00("RibbonButton")]
	[o_00__("1102")]
	internal class RibbonButton : RibbonItem
	{
		// Token: 0x06004C27 RID: 19495 RVA: 0x0020195A File Offset: 0x001FFB5A
		public RibbonButton(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06004C28 RID: 19496 RVA: 0x0020196B File Offset: 0x001FFB6B
		// (set) Token: 0x06004C29 RID: 19497 RVA: 0x00201986 File Offset: 0x001FFB86
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.O_0O_oOOo.0_o. == null)
				{
					this.O_0O_oOOo.0_o. = "";
				}
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06004C2A RID: 19498 RVA: 0x0020198F File Offset: 0x001FFB8F
		// (set) Token: 0x06004C2B RID: 19499 RVA: 0x00201997 File Offset: 0x001FFB97
		[Category("属性")]
		[DisplayName("快捷键")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.3)]
		[Editor(typeof(ShortcutKeysEditor), typeof(UITypeEditor))]
		public Keys ShortcutKeys
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06004C2C RID: 19500 RVA: 0x002019A0 File Offset: 0x001FFBA0
		// (set) Token: 0x06004C2D RID: 19501 RVA: 0x002019A8 File Offset: 0x001FFBA8
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.1)]
		[Description("单击按钮后执行。")]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06004C2E RID: 19502 RVA: 0x002019B1 File Offset: 0x001FFBB1
		// (set) Token: 0x06004C2F RID: 19503 RVA: 0x002019B9 File Offset: 0x001FFBB9
		[o_oo_oOo__(0.2)]
		[Browsable(false)]
		[Category("事件")]
		[Description("双击按钮后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DoubleClick
		{
			get
			{
				return this.OOO0o.oOO.;
			}
			set
			{
				this.OOO0o.oOO. = value;
			}
		}

		// Token: 0x04001F4F RID: 8015
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F50 RID: 8016
		private new Keys <<EMPTY_NAME>>;

		// Token: 0x04001F51 RID: 8017
		private new EventString <<EMPTY_NAME>>;

		// Token: 0x04001F52 RID: 8018
		private EventString <<EMPTY_NAME>>;
	}
}
