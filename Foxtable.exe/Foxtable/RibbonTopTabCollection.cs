using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000494 RID: 1172
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTopTabCollection
	{
		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x0023929F File Offset: 0x0023749F
		// (set) Token: 0x06004FBC RID: 20412 RVA: 0x002392A6 File Offset: 0x002374A6
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[DisplayName("功能区组")]
		[Category("属性")]
		public Hashtable Tabs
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
