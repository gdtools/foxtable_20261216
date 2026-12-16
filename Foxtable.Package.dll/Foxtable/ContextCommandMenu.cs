using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000469 RID: 1129
	[O000o00("ContextCommandMenu")]
	internal class ContextCommandMenu : ContextCommand
	{
		// Token: 0x06004BA5 RID: 19365 RVA: 0x00200D9F File Offset: 0x001FEF9F
		public ContextCommandMenu(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06004BA6 RID: 19366 RVA: 0x00200DB0 File Offset: 0x001FEFB0
		// (set) Token: 0x06004BA7 RID: 19367 RVA: 0x00200DB7 File Offset: 0x001FEFB7
		[o_oo_oOo__(100.0)]
		[Category("属性")]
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

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06004BA8 RID: 19368 RVA: 0x00200DB9 File Offset: 0x001FEFB9
		// (set) Token: 0x06004BA9 RID: 19369 RVA: 0x00200DC1 File Offset: 0x001FEFC1
		[o_00__("1335")]
		[Description("展开菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06004BAA RID: 19370 RVA: 0x00200DCA File Offset: 0x001FEFCA
		// (set) Token: 0x06004BAB RID: 19371 RVA: 0x00200DD2 File Offset: 0x001FEFD2
		[o_00__("1336")]
		[Description("关闭菜单的时候执行。")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06004BAC RID: 19372 RVA: 0x00200DDB File Offset: 0x001FEFDB
		// (set) Token: 0x06004BAD RID: 19373 RVA: 0x00200DDE File Offset: 0x001FEFDE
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

		// Token: 0x04001F10 RID: 7952
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F11 RID: 7953
		private EventString <<EMPTY_NAME>>;
	}
}
