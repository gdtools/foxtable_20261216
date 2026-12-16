using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200046A RID: 1130
	[O000o00("ContextMenu")]
	internal class ContextMenu : RibbonBase
	{
		// Token: 0x06004BAE RID: 19374 RVA: 0x00200DE0 File Offset: 0x001FEFE0
		public ContextMenu(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06004BAF RID: 19375 RVA: 0x00200DF1 File Offset: 0x001FEFF1
		// (set) Token: 0x06004BB0 RID: 19376 RVA: 0x00200DF8 File Offset: 0x001FEFF8
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[o_oo_oOo__(100.0)]
		[Category("属性")]
		[DisplayName("菜单项目")]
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

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x00200DFA File Offset: 0x001FEFFA
		// (set) Token: 0x06004BB2 RID: 19378 RVA: 0x00200E02 File Offset: 0x001FF002
		[o_00__("1329")]
		[Description("打开快捷菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString Popup
		{
			get
			{
				return this.O0o00.0.;
			}
			set
			{
				this.O0o00.0. = value;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06004BB3 RID: 19379 RVA: 0x00200E0B File Offset: 0x001FF00B
		// (set) Token: 0x06004BB4 RID: 19380 RVA: 0x00200E13 File Offset: 0x001FF013
		[o_00__("1330")]
		[Description("关闭快捷菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
		public EventString Closed
		{
			get
			{
				return this.O_0OO.oOO000.;
			}
			set
			{
				this.O_0OO.oOO000. = value;
			}
		}

		// Token: 0x04001F12 RID: 7954
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F13 RID: 7955
		private EventString <<EMPTY_NAME>>;
	}
}
