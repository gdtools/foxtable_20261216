using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000482 RID: 1154
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTopTabCollection
	{
		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06004D02 RID: 19714 RVA: 0x002022C7 File Offset: 0x002004C7
		// (set) Token: 0x06004D03 RID: 19715 RVA: 0x002022CE File Offset: 0x002004CE
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[DisplayName("功能区组")]
		[o_oo_oOo__(5.0)]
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
