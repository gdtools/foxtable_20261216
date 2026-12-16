using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048E RID: 1166
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabCollection
	{
		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06004D5E RID: 19806 RVA: 0x002026C8 File Offset: 0x002008C8
		// (set) Token: 0x06004D5F RID: 19807 RVA: 0x002026CF File Offset: 0x002008CF
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		[o_oo_oOo__(5.0)]
		[DisplayName("功能区")]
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
