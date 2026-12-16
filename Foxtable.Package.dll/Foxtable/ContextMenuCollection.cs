using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200046B RID: 1131
	internal class ContextMenuCollection
	{
		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06004BB6 RID: 19382 RVA: 0x00200E24 File Offset: 0x001FF024
		// (set) Token: 0x06004BB7 RID: 19383 RVA: 0x00200E2B File Offset: 0x001FF02B
		[o_oo_oOo__(5.0)]
		[DisplayName("快捷菜单")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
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
