using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047B RID: 1147
	[O000o00("ContextCommandMenu")]
	internal class ContextCommandMenu : ContextCommand
	{
		// Token: 0x06004E5E RID: 20062 RVA: 0x00237D67 File Offset: 0x00235F67
		public ContextCommandMenu(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06004E5F RID: 20063 RVA: 0x00237D78 File Offset: 0x00235F78
		// (set) Token: 0x06004E60 RID: 20064 RVA: 0x00237D7F File Offset: 0x00235F7F
		[Category("属性")]
		[o_oo_oOo__(100.0)]
		[DisplayName("子菜单项目")]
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

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06004E61 RID: 20065 RVA: 0x00237D81 File Offset: 0x00235F81
		// (set) Token: 0x06004E62 RID: 20066 RVA: 0x00237D89 File Offset: 0x00235F89
		[Category("事件")]
		[Description("展开菜单的时候执行。")]
		[o_00__("1335")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06004E63 RID: 20067 RVA: 0x00237D92 File Offset: 0x00235F92
		// (set) Token: 0x06004E64 RID: 20068 RVA: 0x00237D9A File Offset: 0x00235F9A
		[o_oo_oOo__(4.0)]
		[o_00__("1336")]
		[Description("关闭菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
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

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06004E65 RID: 20069 RVA: 0x00237DA3 File Offset: 0x00235FA3
		// (set) Token: 0x06004E66 RID: 20070 RVA: 0x00237DA6 File Offset: 0x00235FA6
		[Browsable(false)]
		public new EventString Click
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04002000 RID: 8192
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002001 RID: 8193
		private EventString <<EMPTY_NAME>>;
	}
}
