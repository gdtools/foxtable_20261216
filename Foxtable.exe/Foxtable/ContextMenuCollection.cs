using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047D RID: 1149
	internal class ContextMenuCollection
	{
		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06004E6F RID: 20079 RVA: 0x00237DEC File Offset: 0x00235FEC
		// (set) Token: 0x06004E70 RID: 20080 RVA: 0x00237DF3 File Offset: 0x00235FF3
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		[DisplayName("快捷菜单")]
		[o_oo_oOo__(5.0)]
		public Hashtable ContextMenus
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}
	}
}
