using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020004A0 RID: 1184
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabCollection
	{
		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06005017 RID: 20503 RVA: 0x002396A0 File Offset: 0x002378A0
		// (set) Token: 0x06005018 RID: 20504 RVA: 0x002396A7 File Offset: 0x002378A7
		[o_oo_oOo__(5.0)]
		[DisplayName("功能区")]
		[Category("属性")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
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
