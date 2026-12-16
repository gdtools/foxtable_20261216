using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047C RID: 1148
	[O000o00("ContextMenu")]
	internal class ContextMenu : RibbonBase
	{
		// Token: 0x06004E67 RID: 20071 RVA: 0x00237DA8 File Offset: 0x00235FA8
		public ContextMenu(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06004E68 RID: 20072 RVA: 0x00237DB9 File Offset: 0x00235FB9
		// (set) Token: 0x06004E69 RID: 20073 RVA: 0x00237DC0 File Offset: 0x00235FC0
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[DisplayName("菜单项目")]
		[o_oo_oOo__(100.0)]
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

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06004E6A RID: 20074 RVA: 0x00237DC2 File Offset: 0x00235FC2
		// (set) Token: 0x06004E6B RID: 20075 RVA: 0x00237DCA File Offset: 0x00235FCA
		[Category("事件")]
		[o_00__("1329")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("打开快捷菜单的时候执行。")]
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

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06004E6C RID: 20076 RVA: 0x00237DD3 File Offset: 0x00235FD3
		// (set) Token: 0x06004E6D RID: 20077 RVA: 0x00237DDB File Offset: 0x00235FDB
		[Category("事件")]
		[o_00__("1330")]
		[Description("关闭快捷菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04002002 RID: 8194
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002003 RID: 8195
		private EventString <<EMPTY_NAME>>;
	}
}
